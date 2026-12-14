using CommonServices.SqlServerDbEntities;
using Microsoft.EntityFrameworkCore;

namespace CommonServices.DbContexts;

public class SqlServerFantomContext : DbContext
{
    public DbSet<FurnanceView> Furnances { get; set; }

    public DbSet<CastIronOutputView> CastIronOutputViews { get; set; }

    public DbSet<AnShihtaAvg> AnShihtaAvgs { get; set; }

    public DbSet<SlagOutputView> SlagOutputViews { get; set; }

    public DbSet<Material> Materials { get; set; }

    public DbSet<Charge> Charges { get; set; }

    public DbSet<ChargeQuality> ChargeQualities { get; set; }

    public DbSet<VipuskInfoView> VipuskInfoViews { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=s07-fantom; Database=DomCeh; User Id=dvpUSTU; Password=ustu;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnShihtaAvg>()
            .HasKey(u => new { u.DateSh, u.Smena, u.MaterialCode });

        modelBuilder.Entity<CastIronOutputView>()
            .HasNoKey();

        modelBuilder.Entity<VipuskInfoView>()
            .HasNoKey();

        modelBuilder.Entity<SlagOutputView>()
            .HasNoKey();

        modelBuilder.Entity<FurnanceView>()
           .HasNoKey();

        modelBuilder.Entity<Material>()
            .HasNoKey();

        modelBuilder.Entity<Charge>()
           .HasNoKey();

        modelBuilder.Entity<ChargeQuality>()
           .HasNoKey();

        base.OnModelCreating(modelBuilder);
    }
}
