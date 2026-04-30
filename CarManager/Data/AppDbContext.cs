using CarManager.Entity;
using Microsoft.EntityFrameworkCore;

namespace CarManager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Cars> Cars { get; set; }
        public DbSet<CarType> CarTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Cars>()
                .HasOne(c => c.CarType)
                .WithMany(t => t.Cars)
                .HasForeignKey(c => c.CarTypeId);
        }
    }
}
