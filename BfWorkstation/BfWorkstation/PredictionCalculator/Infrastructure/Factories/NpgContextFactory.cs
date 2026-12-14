using CommonServices.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PredictionCalculator.Infrastructure.Factories;

public class NpgContextFactory : IDesignTimeDbContextFactory<NpgContext>
{
    public NpgContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<NpgContext>();
        optionsBuilder.UseNpgsql("User ID=domceh; Password=SqlPassword326; Host=147.45.183.171; Port=15432; Database=domceh; Pooling=true; Connection Lifetime=0;");

        return new NpgContext(optionsBuilder.Options);
    }
}