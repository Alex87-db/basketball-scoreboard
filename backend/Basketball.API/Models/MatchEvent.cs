namespace Basketball.API.Models
{
    public class MatchEvent
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public Match Match { get; set; } = null!;
        
        public EventType Type { get; set; }
        public string Description { get; set; } = string.Empty;
        
        public int? TeamId { get; set; }
        public Team? Team { get; set; }
        
        public int? PlayerId { get; set; }
        public Player? Player { get; set; }
        
        public int Points { get; set; } = 0;
        public int Quarter { get; set; } = 1;
        public TimeSpan GameTime { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum EventType
    {
        Score,
        Foul,
        QuarterStart,
        QuarterEnd,
        Timeout,
        MatchStart,
        MatchEnd
    }
}