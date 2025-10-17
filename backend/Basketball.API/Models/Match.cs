using System.ComponentModel.DataAnnotations;

namespace Basketball.API.Models
{
    public class Match
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        public int HomeTeamId { get; set; }
        public Team HomeTeam { get; set; } = null!;
        
        public int AwayTeamId { get; set; }
        public Team AwayTeam { get; set; } = null!;
        
        public DateTime MatchDate { get; set; } = DateTime.UtcNow;
        
        // Marcador
        public int HomeScore { get; set; } = 0;
        public int AwayScore { get; set; } = 0;
        
        // Temporizador
        public int CurrentQuarter { get; set; } = 1;
        public TimeSpan QuarterTime { get; set; } = TimeSpan.FromMinutes(10);
        public TimeSpan TimeRemaining { get; set; } = TimeSpan.FromMinutes(10);
        public bool IsTimerRunning { get; set; } = false;
        public DateTime? TimerStartTime { get; set; }
        
        // Faltas
        public int HomeFouls { get; set; } = 0;
        public int AwayFouls { get; set; } = 0;
        
        // Estado
        public MatchStatus Status { get; set; } = MatchStatus.Scheduled;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
    }

    public enum MatchStatus
    {
        Scheduled,
        InProgress,
        Paused,
        Finished,
        Cancelled
    }
}