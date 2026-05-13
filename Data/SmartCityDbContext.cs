using Microsoft.EntityFrameworkCore;
using SmartCityBackend.Models;

namespace SmartCityBackend.Data
{
    public class SmartCityDbContext : DbContext
    {
        public SmartCityDbContext(DbContextOptions<SmartCityDbContext> options) : base(options)
        {
        }

        public DbSet<CityState> CityStates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Explicitly configuring owned types just to be safe
            modelBuilder.Entity<CityState>().OwnsOne(c => c.WaterLevel);
            modelBuilder.Entity<CityState>().OwnsOne(c => c.PowerGrid);
            modelBuilder.Entity<CityState>().OwnsOne(c => c.TrafficStatus);
            modelBuilder.Entity<CityState>().OwnsOne(c => c.Weather);
        }
    }
}
