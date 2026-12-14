using CommonServices.NpgDbEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;

namespace CommonServices.DbContexts;

public class NpgContext : DbContext
{
    public DbSet<Furnance> Furnances { get; set; }

    public DbSet<CastIronOutput> CastIronOutputs { get; set; }

    public DbSet<SlagOutput> SlagOutputs { get; set; }

    public DbSet<Material> Materials { get; set; }

    public DbSet<MaterialQuality> MaterialQualities { get; set; }

    public DbSet<Charge> Charges { get; set; }

    public DbSet<ChargeQuality> ChargeQualities { get; set; }

    public DbSet<AvgDataPerFurnance> AvgFurnancesData { get; set; }

    public DbSet<AsutpPrediction> AsutpPredictions { get; set; }
    
    public DbSet<SiPrediction> SiPredictions { get; set; }

    public NpgContext(DbContextOptions<NpgContext> options) : base(options)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        // При добавлении миграции увеличить до 5 минут
        base.Database.SetCommandTimeout(30);
    }

    // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    // {
    //     optionsBuilder.UseNpgsql("User ID=postgres; Password=2174583; Host=localhost; Port=5432; Database=mydb; Pooling=true; Connection Lifetime=0;");
    //     //optionsBuilder.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Debug);
    // }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AsutpPrediction>()
            .HasIndex(x => new { x.FurnaceId, x.DateBeg });

        modelBuilder.Entity<CastIronOutput>()
            .HasKey(x => new { x.OutputNumber, x.StartedAt });

        modelBuilder.Entity<CastIronOutput>()
            .HasIndex(x => new { x.OutputNumber, x.StartedAt });

        modelBuilder.Entity<SlagOutput>()
            .HasKey(x => new { x.OutputNumber, x.StartedAt });

        modelBuilder.Entity<SlagOutput>()
            .HasIndex(x => new { x.OutputNumber, x.StartedAt });

        modelBuilder.Entity<Charge>()
            .HasKey(x => new { x.Date, x.FurnanceNumber, x.MaterialCode });

        modelBuilder.Entity<Charge>()
            .HasIndex(x => new { x.Date, x.FurnanceNumber, x.MaterialCode });

        modelBuilder.Entity<ChargeQuality>()
            .HasIndex(x => new { x.Date, x.MaterialCode });

        modelBuilder.Entity<AvgDataPerFurnance>()
            .HasKey(x => new { x.FurnanceID, x.StartedAt, x.Period });

        modelBuilder.Entity<AvgDataPerFurnance>()
            .HasIndex(x => new { x.FurnanceID, x.StartedAt, x.Period });

        base.OnModelCreating(modelBuilder);
    }
}
