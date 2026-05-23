using Microsoft.EntityFrameworkCore;
using StellarEventTrackerAPI.Models;

namespace StellarEventTrackerAPI.Data
{
    public class GalaxyDbContext : DbContext
    {
        public GalaxyDbContext(DbContextOptions<GalaxyDbContext> options) : base(options)
        {
        }
        public DbSet<CelestialEvent> CelestialEvents { get; set; }
        public DbSet<User> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(u => u.CelestialEvents)
                .WithOne(e => e.User)
                .HasForeignKey(e => e.UserId);
        }
    }
}
