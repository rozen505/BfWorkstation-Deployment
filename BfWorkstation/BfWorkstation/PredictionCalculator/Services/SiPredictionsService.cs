using CommonServices.DbContexts;
using CommonServices.NpgDbEntities;
using CommonServices.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Charge = CommonServices.NpgDbEntities.Charge;

namespace PredictionCalculator.Services;

public class SiPredictionsService(ILogger<SiPredictionsService> logger, 
    NpgContext context,
    ChargeService chargeService,
    IOptions<PredictionCalculationOptions> options)
{
    // Для Si модель использует 7 интервалов назад от момента пробы.
    private static readonly double[] TurnoverFactors = [0.5, 0.5, 0.5, 0.5, 0.5, 0.5, 1.0];

    private List<Material> _materials = null!;

    // Reuse the same calculation in the web pipeline without deleting/inserting DB rows.
    public async Task<List<SiPrediction>> CalculateReleaseAsync(int furnaceId, DateTime dateBeg,
        DateTime dateEnd, CancellationToken cancellationToken)
    {
        _materials ??= await context.Materials.AsNoTracking().ToListAsync(cancellationToken);
        var lastCharge = await context.Charges.AsNoTracking()
            .Where(x => x.FurnanceNumber == furnaceId && x.Date < dateEnd)
            .OrderByDescending(x => x.Date).Select(x => (DateTime?)x.Date).FirstOrDefaultAsync(cancellationToken);
        // A truncated backup must not silently use an old charge as the current burden.
        if (lastCharge is null || dateEnd - lastCharge.Value > TimeSpan.FromHours(1)) return [];
        return await CalculatePredictions(new BurdenReleaseContext(furnaceId, dateBeg, dateEnd), cancellationToken);
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var calculationOptions = options.Value;
        var furnaces = await context.Furnances
            .Where(x => calculationOptions.FurnaceNumbers.Contains(x.FurnanceNumber))
            .OrderBy(x => x.FurnanceNumber)
            .ToListAsync(cancellationToken);

        var missingFurnaces = calculationOptions.FurnaceNumbers
            .Except(furnaces.Select(x => x.FurnanceNumber))
            .ToArray();
        if (missingFurnaces.Length > 0)
        {
            logger.LogWarning(
                "В справочнике не найдены печи: {FurnaceNumbers}",
                string.Join(", ", missingFurnaces));
        }

        foreach (var furnace in furnaces)
        {
            await ProcessData(furnace, calculationOptions.ReleasesCount, cancellationToken);
        }
    }

    private async Task ProcessData(
        Furnance furnace,
        int releasesCount,
        CancellationToken cancellationToken)
    {
        _materials = await context.Materials.ToListAsync(cancellationToken);

        // Расчёт шихты является входом прогноза, поэтому он не должен ждать лабораторный
        // анализ текущего чугуна или шлака.
        var releases = await context.CastIronOutputs
            .Where(x =>
                x.FurnanceNumber == furnace.FurnanceNumber &&
                x.StartedAt != default &&
                x.StoppedAt != default)
            .OrderByDescending(x => x.StartedAt)
            .Select(x => new BurdenReleaseContext(
                x.FurnanceNumber,
                x.StartedAt,
                x.StoppedAt))
            .Take(releasesCount)
            .ToListAsync(cancellationToken);

        if (releases.Count == 0)
        {
            logger.LogWarning("Для печи {FurnaceId} не найдено выпусков с корректными датами.", furnace.FurnanceNumber);
            return;
        }

        var processedCount = 0;
        foreach (var release in releases)
        {
            var predictions = new List<SiPrediction>();
            try
            {
                predictions = await CalculatePredictions(release, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка при расчёте SiPredictions для печи {FurnaceId} выпуск {DateBeg}", release.FurnaceId, release.DateBeg);
            }

            if (predictions.Count > 0)
            {
                var utcDateBeg = DateTime.SpecifyKind(release.DateBeg, DateTimeKind.Utc);
                var utcDateEnd = DateTime.SpecifyKind(release.DateEnd, DateTimeKind.Utc);

                await context.SiPredictions
                    .Where(x => x.FurnaceId == release.FurnaceId && x.DateBeg == utcDateBeg && x.DateEnd == utcDateEnd)
                    .ExecuteDeleteAsync(cancellationToken);

                await context.SiPredictions.AddRangeAsync(predictions, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
            }

            logger.LogInformation(
                "Обработан Si-выпуск печи №{FurnaceId} от {DateTime}. {ProcessedCount} / {ReleasesCount}",
                release.FurnaceId,
                release.DateBeg,
                ++processedCount,
                releases.Count);
        }
    }

    private async Task<List<SiPrediction>> CalculatePredictions(BurdenReleaseContext release, CancellationToken cancellationToken)
    {
        var furnace = await context.Furnances
            .FirstOrDefaultAsync(x => x.FurnanceNumber == release.FurnaceId, cancellationToken);

        if (furnace == null)
        {
            return [];
        }

        // В текущей реализации используем конец выпуска как ближайший аналог момента взятия пробы.
        var anchorDate = release.DateEnd;
        var charges = await context.Charges
            .Where(x => x.FurnanceNumber == release.FurnaceId && x.Date < anchorDate)
            .OrderByDescending(x => x.Date)
            .Take(3000)
            .ToListAsync(cancellationToken);

        if (charges.Count == 0)
        {
            return [];
        }

        var periodStart = charges.Min(x => x.Date);
        var materialCodes = charges.Select(x => x.MaterialCode).ToHashSet();

        var chargeQualities = await context.ChargeQualities
            .Where(x => materialCodes.Contains(x.MaterialCode) 
                && x.Date <= anchorDate 
                && x.Date >= periodStart.AddDays(-14))
            .OrderByDescending(x => x.Date)
            .ToListAsync(cancellationToken);

        var materialQualities = await context.MaterialQualities
            .Where(x => materialCodes.Contains(x.MaterialCode) && x.DateStart <= anchorDate)
            .OrderByDescending(x => x.DateStart)
            .ToListAsync(cancellationToken);

        var result = new List<SiPrediction>();
        var segmentCharges = new List<Charge>();
        var accumulatedVolume = 0d;
        var turnoverIndex = 0;
        var segmentEnd = anchorDate;
        var furnaceVolume = chargeService.GetFurnaceVolume(furnace);

        foreach (var charge in charges)
        {
            var material = _materials.FirstOrDefault(x => x.Code == charge.MaterialCode);
            if (material == null)
            {
                continue;
            }

            // Идём назад по загрузкам и копим объём шихты, пока не набран очередной оборот.
            accumulatedVolume += (charge.Weight / 1000.0) / chargeService.GetBulkDensity(material);
            segmentCharges.Add(charge);

            if (accumulatedVolume < furnaceVolume * TurnoverFactors[turnoverIndex])
            {
                continue;
            }

            var segmentStart = charge.Date;

            // Для найденного интервала собираем массы оксидов по материалам шихты.
            var segmentMasses = chargeService.CalculateSegmentMaterials(segmentCharges, _materials, chargeQualities, materialQualities);

            if (!segmentMasses.HasAnyMass)
            {
                return [];
            }

            foreach (var masses in segmentMasses.Masses)
            {
                result.Add(new SiPrediction
                {
                    FurnaceId = release.FurnaceId,
                    DateBeg = DateTime.SpecifyKind(release.DateBeg, DateTimeKind.Utc),
                    DateEnd = DateTime.SpecifyKind(release.DateEnd, DateTimeKind.Utc),
                    DateBegOborot = DateTime.SpecifyKind(segmentStart, DateTimeKind.Utc),
                    DateEndOborot = DateTime.SpecifyKind(segmentEnd, DateTimeKind.Utc),
                    Oborot = turnoverIndex + 1,
                    OborotMinutes = (int)Math.Round((segmentEnd - segmentStart).TotalMinutes, MidpointRounding.AwayFromZero),
                    Mass = masses.Mass,
                    FeMass = masses.FeMass,
                    CaOMass = masses.CaOMass,
                    SiO2Mass = masses.SiO2Mass,
                    Al2O3Mass = masses.Al2O3Mass,
                    MgOMass = masses.MgOMass,
                    MaterialType = masses.MaterialType
                });
            }

            segmentCharges.Clear();
            accumulatedVolume = 0;
            segmentEnd = segmentStart;
            turnoverIndex++;

            if (turnoverIndex >= TurnoverFactors.Length)
            {
                break;
            }
        }

        return result.Count == TurnoverFactors.Length * 4 ? result : [];
    }

    private sealed record BurdenReleaseContext(int FurnaceId, DateTime DateBeg, DateTime DateEnd);
}
