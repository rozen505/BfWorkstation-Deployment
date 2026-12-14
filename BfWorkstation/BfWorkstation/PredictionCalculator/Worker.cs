using CommonServices.DbContexts;
using CommonServices.Models.Charges;
using CommonServices.NpgDbEntities;
using CommonServices.Services;
using Microsoft.EntityFrameworkCore;
using PredictionCalculator.Services;

namespace PredictionCalculator;

public class Worker(
    ILogger<Worker> logger,
    AsutpPredictionsService asutpPredictionsService,
    SiPredictionsService siPredictionsService,
    NpgContext context,
    ChargeService chargeService) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            }

            await CalcCharge();

            //await asutpPredictionsService.StartAsync(stoppingToken);
            await siPredictionsService.StartAsync(stoppingToken);

            await Task.Delay(1000, stoppingToken);

            break;
        }
    }

    private async Task CalcCharge()
    {
        var startDate = new DateTime(2025, 4, 22, 12, 0, 0);
        var endDate = new DateTime(2025, 4, 24, 12, 0, 0);

        //var startDate = new DateTime(2025, 4, 23, 7, 26, 0);
        //var endDate = new DateTime(2025, 4, 23, 9, 34, 0);
        var furnaceId = 1;

        var materials = await context.Materials.ToListAsync();

        var charges = await context.Charges
            .Where(x => x.FurnanceNumber == furnaceId && x.Date >= startDate && x.Date <= endDate)
            .OrderBy(x => x.Date)
            .ToListAsync();


        var materialCodes = charges.Select(x => x.MaterialCode).ToHashSet();

        var chargeQualities = await context.ChargeQualities
            .Where(x => materialCodes.Contains(x.MaterialCode) && x.Date <= endDate && x.Date >= startDate.AddDays(-14))
            .OrderBy(x => x.Date)
            .ToListAsync();

        var materialQualities = await context.MaterialQualities
            .Where(x => materialCodes.Contains(x.MaterialCode) && x.DateStart <= endDate)
            .OrderBy(x => x.DateStart)
            .ToListAsync();

        var data = chargeService.CalculateBurdenReleases(charges, materials, chargeQualities, materialQualities);

        //foreach (var item in data)
        //{
        //    Console.WriteLine($"{item.DateBeg};{item.CaOContents};{item.SiO2Contents};{item.Al2O3Contents};{item.MgOContents}");
        //}
    }
}
