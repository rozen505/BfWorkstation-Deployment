using CommonServices.DbContexts;
using CommonServices.Services;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PredictionCalculator;
using PredictionCalculator.Services;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services
    .AddOptions<PredictionCalculationOptions>()
    .Bind(builder.Configuration.GetSection(PredictionCalculationOptions.SectionName))
    .Validate(options => options.FurnaceNumbers.Length > 0, "At least one furnace number is required.")
    .Validate(options => options.ReleasesCount > 0, "ReleasesCount must be positive.")
    .ValidateOnStart();

#region -- Database

var domcehConnectionString = builder.Configuration.GetConnectionString("Domceh");
builder.Services.AddDbContext<NpgContext>(options =>
{
    options.UseNpgsql(domcehConnectionString, npgsqlOptions =>
    {
        npgsqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null);
    });
}, ServiceLifetime.Singleton);

#endregion

#region -- Services

builder.Services.AddSingleton<AsutpPredictionsService>();
builder.Services.AddSingleton<SiPredictionsService>();
builder.Services.AddSingleton<ChargeService>();

#endregion

var host = builder.Build();
host.Run();
