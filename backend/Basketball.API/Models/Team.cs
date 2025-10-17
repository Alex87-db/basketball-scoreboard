using System.ComponentModel.DataAnnotations;

namespace Basketball.API.Models
{
    public class Team
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string City { get; set; } = string.Empty;
        
        [StringLength(7)]
        public string PrimaryColor { get; set; } = "#000000";
        
        [StringLength(7)]
        public string SecondaryColor { get; set; } = "#FFFFFF";
        
        public string LogoUrl { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public List<Player> Players { get; set; } = new();
        public List<Match> HomeMatches { get; set; } = new();
        public List<Match> AwayMatches { get; set; } = new();
    }
}