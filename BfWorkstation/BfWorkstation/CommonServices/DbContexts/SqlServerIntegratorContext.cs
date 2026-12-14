using CommonServices.SqlServerDbEntities;
using Microsoft.EntityFrameworkCore;

namespace CommonServices.DbContexts
{
    public class SqlServerIntegratorContext : DbContext
    {
        public DbSet<AvgValuesPerMinute> AvgValuesPerMinutes { get; set; }

        public DbSet<AvgValuesPerHour> AvgValuesPerHours { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=s07-integrator; Database=ASUTP; User Id=link; Password=link;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AvgValuesPerMinute>()
               .HasNoKey();

            modelBuilder.Entity<AvgValuesPerHour>()
               .HasNoKey();

            base.OnModelCreating(modelBuilder);
        }
    }
}
