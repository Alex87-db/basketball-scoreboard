using Microsoft.EntityFrameworkCore;
using Basketball.API.Models;

namespace Basketball.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<MatchEvent> MatchEvents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración de User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
            });

            // Configuración de Team
            modelBuilder.Entity<Team>(entity =>
            {
                entity.HasIndex(t => t.Name);
            });

            // Configuración de Player
            modelBuilder.Entity<Player>(entity =>
            {
                entity.HasIndex(p => p.TeamId);
                entity.HasIndex(p => p.Name);
                
                entity.HasOne(p => p.Team)
                    .WithMany(t => t.Players)
                    .HasForeignKey(p => p.TeamId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración de Match
            modelBuilder.Entity<Match>(entity =>
            {
                entity.HasIndex(m => m.Status);
                entity.HasIndex(m => m.MatchDate);
                
                entity.HasOne(m => m.HomeTeam)
                    .WithMany(t => t.HomeMatches)
                    .HasForeignKey(m => m.HomeTeamId)
                    .OnDelete(DeleteBehavior.Restrict);
                    
                entity.HasOne(m => m.AwayTeam)
                    .WithMany(t => t.AwayMatches)
                    .HasForeignKey(m => m.AwayTeamId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de MatchEvent
            modelBuilder.Entity<MatchEvent>(entity =>
            {
                entity.HasIndex(e => e.MatchId);
                entity.HasIndex(e => e.CreatedAt);
                
                entity.HasOne(e => e.Match)
                    .WithMany()
                    .HasForeignKey(e => e.MatchId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}