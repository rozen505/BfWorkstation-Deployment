using CommonServices.DbContexts;
using CommonServices.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Quartz;
using Quartz.Simpl;

namespace DbDataTransferApp;

public class Program
{
    public static async Task Main(string[] args)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        var debugDir = $"bin{Path.DirectorySeparatorChar}Debug{Path.DirectorySeparatorChar}net8.0";
        var startDir = Directory.GetCurrentDirectory().Replace(debugDir, "");

        var builder = Host.CreateDefaultBuilder(args);
        var host = builder.ConfigureServices(ConfigureServices)
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
            })
            .ConfigureServices((hostContext, services) =>
            {
                services.AddHostedService<Worker>();
            })
            .UseContentRoot(startDir)
            .Build();

        host.Run();
    }

    private static void ConfigureServices(HostBuilderContext builder, IServiceCollection services)
    {
        var domcehConnectionString = builder.Configuration.GetConnectionString("Domceh");
        
        services.AddDbContext<NpgContext>(options =>
        {
            options.UseNpgsql(domcehConnectionString, npgsqlOptions =>
            {
                npgsqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null);
            });
        });

        services.AddQuartz(q =>
        {
            q.UseJobFactory<MicrosoftDependencyInjectionJobFactory>();
            q.UseDefaultThreadPool(t => t.MaxConcurrency = 100);

            q.AddJob<Daily>(Daily.Key, opts => opts.StoreDurably());
            q.AddJob<Hourly>(Hourly.Key, opts => opts.StoreDurably());
            q.AddJob<OnceIn5Minutes>(OnceIn5Minutes.Key, opts => opts.StoreDurably());

            q.AddTrigger(opts => opts
                .ForJob(Daily.Key)
                .WithIdentity("DailyTrigger", "group1")
                .WithSimpleSchedule(x => x.WithIntervalInHours(24)
                    .RepeatForever())
                .StartNow());

            q.AddTrigger(opts => opts
                .ForJob(Hourly.Key)
                .WithIdentity("HourlyTrigger", "group2")
                .WithSimpleSchedule(x => x.WithIntervalInHours(1)
                    .RepeatForever())
                .StartNow());

            q.AddTrigger(opts => opts
                .ForJob(OnceIn5Minutes.Key)
                .WithIdentity("OnceIn5MinutesTrigger", "group3")
                .WithSimpleSchedule(x => x.WithIntervalInMinutes(5)
                    .RepeatForever())
                .StartNow());
        });

        services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        //services.AddScoped<>();
    }
}