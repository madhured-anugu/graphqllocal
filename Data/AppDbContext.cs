using Microsoft.EntityFrameworkCore;
using GraphQLApp.Models;

namespace GraphQLApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<AppStatus> AppStatus { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed initial status data
            modelBuilder.Entity<AppStatus>().HasData(
                new AppStatus 
                { 
                    Id = 1, 
                    Companion = "active",
                    CurrentStreaming = "bwo-25",
                    Bwo24 = "active",
                    Bwo25 = "active",
                    LastUpdated = DateTime.UtcNow 
                }
            );
        }
    }
}
