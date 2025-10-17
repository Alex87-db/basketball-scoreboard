using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using Basketball.API.Data;
using Basketball.API.Models;
using Basketball.API.Hubs;

namespace Basketball.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<ScoreHub> _hubContext;

        public MatchesController(ApplicationDbContext context, IHubContext<ScoreHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        // GET: api/matches
        [HttpGet]
        public async Task<ActionResult<List<Match>>> GetMatches()
        {
            var matches = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .OrderByDescending(m => m.MatchDate)
                .ToListAsync();

            return matches;
        }

        // GET: api/matches/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Match>> GetMatch(int id)
        {
            var match = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (match == null)
            {
                return NotFound();
            }

            return match;
        }

        // POST: api/matches
        [HttpPost]
        public async Task<ActionResult<Match>> CreateMatch(CreateMatchRequest request)
        {
            var match = new Match
            {
                Name = request.Name,
                HomeTeamId = request.HomeTeamId,
                AwayTeamId = request.AwayTeamId,
                MatchDate = request.MatchDate,
                Status = MatchStatus.Scheduled,
                CreatedAt = DateTime.UtcNow
            };

            _context.Matches.Add(match);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMatch), new { id = match.Id }, match);
        }

        // POST: api/matches/5/score
        [HttpPost("{id}/score")]
        public async Task<ActionResult> UpdateScore(int id, ScoreUpdateRequest request)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match == null) return NotFound();

            // Calcular nuevos puntos
            int pointsChange = request.Operation == "add" ? request.Points : -request.Points;
            
            if (request.Team == "home")
            {
                match.HomeScore = Math.Max(0, match.HomeScore + pointsChange);
            }
            else
            {
                match.AwayScore = Math.Max(0, match.AwayScore + pointsChange);
            }

            // Crear evento
            var matchEvent = new MatchEvent
            {
                MatchId = id,
                Type = EventType.Score,
                Points = pointsChange,
                TeamId = request.Team == "home" ? match.HomeTeamId : match.AwayTeamId,
                Description = $"{(request.Operation == "add" ? "+" : "-")}{request.Points} puntos - {request.Team}",
                Quarter = match.CurrentQuarter,
                GameTime = match.QuarterTime - match.TimeRemaining,
                CreatedAt = DateTime.UtcNow
            };

            _context.MatchEvents.Add(matchEvent);
            await _context.SaveChangesAsync();

            // Enviar actualización en tiempo real
            var scoreUpdate = new ScoreUpdate
            {
                MatchId = id,
                HomeScore = match.HomeScore,
                AwayScore = match.AwayScore,
                LastAction = matchEvent.Description
            };

            await _hubContext.Clients.Group($"match-{id}").SendAsync("ScoreUpdated", scoreUpdate);

            return Ok(new { message = "Puntos actualizados", matchEvent.Description });
        }

        // POST: api/matches/5/start
        [HttpPost("{id}/start")]
        public async Task<ActionResult> StartMatch(int id)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match == null) return NotFound();

            match.Status = MatchStatus.InProgress;
            match.IsTimerRunning = true;
            match.StartedAt = DateTime.UtcNow;
            match.TimerStartTime = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Enviar actualización
            var timerUpdate = new TimerUpdate
            {
                MatchId = id,
                TimeRemaining = match.TimeRemaining,
                CurrentQuarter = match.CurrentQuarter,
                IsTimerRunning = true
            };

            await _hubContext.Clients.Group($"match-{id}").SendAsync("TimerUpdated", timerUpdate);

            return Ok(new { message = "Partido iniciado" });
        }

        // POST: api/matches/5/pause
        [HttpPost("{id}/pause")]
        public async Task<ActionResult> PauseMatch(int id)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match == null) return NotFound();

            match.IsTimerRunning = false;
            match.Status = MatchStatus.Paused;

            await _context.SaveChangesAsync();

            var timerUpdate = new TimerUpdate
            {
                MatchId = id,
                TimeRemaining = match.TimeRemaining,
                CurrentQuarter = match.CurrentQuarter,
                IsTimerRunning = false
            };

            await _hubContext.Clients.Group($"match-{id}").SendAsync("TimerUpdated", timerUpdate);

            return Ok(new { message = "Partido pausado" });
        }
    }

    public class CreateMatchRequest
    {
        public string Name { get; set; } = string.Empty;
        public int HomeTeamId { get; set; }
        public int AwayTeamId { get; set; }
        public DateTime MatchDate { get; set; } = DateTime.UtcNow;
    }

    public class ScoreUpdateRequest
    {
        public string Team { get; set; } = "home"; // "home" or "away"
        public int Points { get; set; } = 2;
        public string Operation { get; set; } = "add"; // "add" or "subtract"
        public int? PlayerId { get; set; }
    }
}