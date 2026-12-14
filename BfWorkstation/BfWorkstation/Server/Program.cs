using CommonServices.JobsServices;
using CommonServices.DbContexts;
using CommonServices;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Server.Services;
using Server.SlagPrediction;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior ", true);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var mapper = new MapperConfiguration(x => x.AddProfile<MapperProfile>()).CreateMapper();

builder.Services.AddSingleton(mapper);

// builder.Services.AddDbContext<NpgContext>();
builder.Services.AddDbContext<SqlServerFantomContext>();
builder.Services.AddDbContext<SqlServerIntegratorContext>();

builder.Services.AddTransient<LoggerService>();
builder.Services.AddTransient<DailyJobService>();
builder.Services.AddTransient<HourlyJobService>();
builder.Services.AddTransient<OnceIn5MinutesJobService>();

builder.Services.AddTransient<DataAccessService>();
builder.Services.AddScoped<MaterialService>();
builder.Services.AddScoped<SlagPredictionInputFactory>();
builder.Services.AddScoped<ForecastDataService>();
builder.Services.AddScoped<ForecastHistoryService>();
builder.Services.AddScoped<CommonServices.Services.ChargeService>();
builder.Services.AddScoped<PredictionCalculator.Services.SiPredictionsService>();
builder.Services.Configure<PredictionCalculator.PredictionCalculationOptions>(_ => { });
builder.Services.AddSingleton<ForecastStateStore>();
builder.Services.AddSingleton<ForecastModelService>();
builder.Services.AddSingleton<ModelRebuildCoordinator>();
builder.Services.AddHostedService(provider => provider.GetRequiredService<ModelRebuildCoordinator>());

builder.Services
    .AddOptions<SlagPredictionApiOptions>()
    .Bind(builder.Configuration.GetSection(SlagPredictionApiOptions.SectionName))
    .Validate(
        options => Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _),
        "SlagPredictionApi:BaseUrl must be an absolute URL.")
    .Validate(
        options => options.TimeoutSeconds > 0,
        "SlagPredictionApi:TimeoutSeconds must be positive.")
    .Validate(options => options.TrainingTimeoutSeconds > 0,
        "SlagPredictionApi:TrainingTimeoutSeconds must be positive.")
    .ValidateOnStart();

builder.Services.AddHttpClient<SlagPredictionApiClient>((serviceProvider, client) =>
{
    var options = serviceProvider
        .GetRequiredService<Microsoft.Extensions.Options.IOptions<SlagPredictionApiOptions>>()
        .Value;
    client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(options.TrainingTimeoutSeconds);
});

var domcehConnectionString = builder.Configuration.GetConnectionString("Domceh");
builder.Services.AddDbContext<NpgContext>(options =>
{
    options.UseNpgsql(domcehConnectionString, npgsqlOptions =>
    {
        npgsqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null);
    });
});

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await using var scope = app.Services.CreateAsyncScope();

    var db = scope.ServiceProvider.GetRequiredService<NpgContext>();

    await db.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors(x =>
        x.AllowAnyHeader()
        .AllowAnyMethod()
        .AllowAnyOrigin()
    );
}

app.UseAuthorization();

app.MapControllers();

app.Run();
