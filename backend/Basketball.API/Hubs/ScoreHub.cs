using Microsoft.AspNetCore.SignalR;
using Basketball.API.Models;

namespace Basketball.API.Hubs
{
    public class ScoreHub : Hub
    {
        // Unirse a un partido específico
        public async Task JoinMatch(string matchId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"match-{matchId}");
            await Clients.Group($"match-{matchId}").SendAsync("UserJoined", $"Usuario conectado al partido {matchId}");
        }

        // Salir de un partido
        public async Task LeaveMatch(string matchId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"match-{matchId}");
        }

        // Enviar actualización de marcador
        public async Task SendScoreUpdate(string matchId, ScoreUpdate scoreUpdate)
        {
            await Clients.Group($"match-{matchId}").SendAsync("ScoreUpdated", scoreUpdate);
        }

        // Enviar actualización de tiempo
        public async Task SendTimerUpdate(string matchId, TimerUpdate timerUpdate)
        {
            await Clients.Group($"match-{matchId}").SendAsync("TimerUpdated", timerUpdate);
        }

        // Enviar actualización de faltas
        public async Task SendFoulUpdate(string matchId, FoulUpdate foulUpdate)
        {
            await Clients.Group($"match-{matchId}").SendAsync("FoulUpdated", foulUpdate);
        }
    }

    // Clases para las actualizaciones
    public class ScoreUpdate
    {
        public int MatchId { get; set; }
        public int HomeScore { get; set; }
        public int AwayScore { get; set; }
        public string LastAction { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class TimerUpdate
    {
        public int MatchId { get; set; }
        public TimeSpan TimeRemaining { get; set; }
        public int CurrentQuarter { get; set; }
        public bool IsTimerRunning { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class FoulUpdate
    {
        public int MatchId { get; set; }
        public int HomeFouls { get; set; }
        public int AwayFouls { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}