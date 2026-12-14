using CommonServices.DbContexts;
using CommonServices.NpgDbEntities;
using Microsoft.EntityFrameworkCore;
using UBFBaseLibrary;
using Charge = CommonServices.NpgDbEntities.Charge;

namespace PredictionCalculator.Services;

public class AsutpPredictionsService(ILogger<AsutpPredictionsService> logger, NpgContext context)
{
    private readonly UBF_NSI _nsi = UBF_NSI.GetDefaultNSI();

    private List<Material> _materials = null!;

    private async Task ProcessData(Furnance furnace)
    {
        _materials = await context.Materials.ToListAsync();

        var releases = await context.CastIronOutputs
            .Where(r => r.StartedAt != default && r.FurnanceNumber == furnace.FurnanceNumber)
            .Select(r => new
            {
                DateBeg = r.StartedAt,
                DateEnd = r.StoppedAt,
                FurnaceId = r.FurnanceNumber
            })
            .OrderByDescending(r => r.DateBeg)
            .ToListAsync();

        if (releases.Count == 0)
        {
            logger.LogWarning("CastIronOutputs не содержит выпусков (DateBeg). Нечего рассчитывать.");
            return;
        }

        const int releasesCount = 1300;
        var processedCount = 0;
        foreach (var rel in releases.Take(releasesCount))
        {
            var predictions = new List<AsutpPrediction>();
            try
            {
                predictions = await CalculatePredictions(rel.DateBeg, rel.FurnaceId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка при расчёте для печи {furnace} выпуск {beg}", rel.FurnaceId, rel.DateBeg);
            }

            if (predictions.Count > 0)
            {
                // Удалить предыдущие записи
                var utcDate = DateTime.SpecifyKind(rel.DateBeg, DateTimeKind.Utc);

                await context.AsutpPredictions
                    .Where(x => x.DateBeg == utcDate && x.FurnaceId == rel.FurnaceId)
                    .ExecuteDeleteAsync();
                await context.SaveChangesAsync();

                // Вставить новые записи
                await context.AsutpPredictions.AddRangeAsync(predictions);
                await context.SaveChangesAsync();
            }

            logger.LogInformation("Обработан выпуск печи №{FurnaceId} от {DateTime}. {ProcessedCount} / {ReleasesCount}", 
                rel.FurnaceId, 
                rel.DateBeg, 
                ++processedCount, 
                releasesCount);
        }
    }

    /// <summary>
    /// Рассчитать предсказания для одного выпуска (используем charges между dateBeg..dateEnd).
    /// Деление на обороты выполняется накоплением объёма (k-массив из документации).
    /// </summary>
    private async Task<List<AsutpPrediction>> CalculatePredictions(DateTime dateBeg, int furnaceId)
    {
        var furnace = await context.Furnances
            .FirstOrDefaultAsync(x => x.FurnanceNumber == furnaceId);

        if (furnace == null)
            return [];

        // k из документации
        var k = new[] { 0.2, 0.2, 0.2, 0.2, 0.2, 0.5, 0.5, 1.0, 1.0 };
        var pechVolume = GetFurnaceVolume(furnace);

        // Берём историю до начала выпуска и двигаемся назад во времени
        var charges = await context.Charges
            .Where(x => x.FurnanceNumber == furnaceId && x.Date < dateBeg)
            .OrderByDescending(x => x.Date)
            .Take(3000)
            .ToListAsync();

        if (charges.Count == 0)
            return [];

        var result = new List<AsutpPrediction>();

        var volume = 0d;
        var oborot = 1;

        var dateSegmentEnd = dateBeg; // конец первого оборота — начало выпуска

        var segmentCharges = new List<Charge>();

        foreach (var charge in charges)
        {
            var material = _materials.FirstOrDefault(m => m.Code == charge.MaterialCode);
            if (material == null) continue;

            var bulkDensity = GetBulkDensity(material);
            var weightT = charge.Weight / 1000.0;

            // накапливаем объём
            volume += weightT / bulkDensity;
            segmentCharges.Add(charge);

            // проверяем выполнение условия для k[оборота]
            if (volume >= pechVolume * k[oborot - 1])
            {
                var dateSegmentStart = charge.Date; // начальная дата меняется после каждого оборота

                var avgData = await GetPeriodAvgData(dateSegmentStart, dateSegmentEnd, furnaceId);
                var oreLoad = CalculateOreLoad(segmentCharges);
                
                var blastFlowM3Min = avgData.HotBlastRashod.HasValue ? avgData.HotBlastRashod.Value / 60.0 : 0.0;

                var naturalGasM3Min = avgData.NaturalGasFlow.HasValue ? avgData.NaturalGasFlow.Value / 60.0 : 0.0;

                // 1. Доля природного газа в дутье, %
                var gasSharePercent = blastFlowM3Min > 0 ? 100.0 * naturalGasM3Min / blastFlowM3Min : 0.0;

                // 2. Выход горнового газа, м3/мин (без влаги)
                var hearthGasOutput = blastFlowM3Min + naturalGasM3Min;

                // 3. Тепловой показатель
                var heatIndex = blastFlowM3Min * (avgData.HotBlastTemp ?? 0) * (1.0 + 0.01 * (avgData.HotBlastO2 ?? 0));

                // фильтр неактивных интервалов
                if (!(avgData.HotBlastO2 is null or 0 && oreLoad == 0))
                {
                    result.Add(new AsutpPrediction
                    {
                        FurnaceId = furnaceId,
                        DateBeg = DateTime.SpecifyKind(dateBeg, DateTimeKind.Utc),

                        Oborot = oborot,
                        DateBegOborot = DateTime.SpecifyKind(dateSegmentStart, DateTimeKind.Utc),
                        DateEndOborot = DateTime.SpecifyKind(dateSegmentEnd, DateTimeKind.Utc),
                        OborotMinutes = (int)(dateSegmentEnd - dateSegmentStart).TotalMinutes,

                        BlastFlowRate = avgData.HotBlastRashod ?? 0,
                        BlastOxygenContent = avgData.HotBlastO2 ?? 0,
                        BlastTemperature = avgData.HotBlastTemp ?? 0,
                        NaturalGasFlow = avgData.NaturalGasFlow ?? 0,
                        BlastHumidity = avgData.HotBlastSteamFlow ?? 0,
                        OreLoad = oreLoad,
                        
                        GasSharePercent = gasSharePercent,
                        HearthGasOutput = hearthGasOutput,
                        HeatIndex = heatIndex
                    });
                }

                // сбрасываем
                volume = 0;
                segmentCharges.Clear();

                dateSegmentEnd = dateSegmentStart;
                oborot++;

                if (oborot > 9)
                    break;
            }
        }

        // Прогноз делается если точно 9 оборотов
        if (result.Count == 9)
            return result;

        return [];
    }

    /// <summary>
    /// Возвращает средние значения по данному периоду (без бросания исключения при пустом наборе).
    /// </summary>
    private async Task<AvgDataPerFurnance> GetPeriodAvgData(DateTime dateBeg, DateTime dateEnd, int furnaceId)
    {
        var data = await context.AvgFurnancesData
            .Where(x => x.FurnanceID == furnaceId && x.StartedAt >= dateBeg && x.StartedAt <= dateEnd)
            .ToListAsync();

        return new AvgDataPerFurnance
        {
            HotBlastRashod = SafeAvg(d => d.HotBlastRashod),
            HotBlastO2 = SafeAvg(d => d.HotBlastO2),
            HotBlastTemp = SafeAvg(d => d.HotBlastTemp),
            NaturalGasFlow = SafeAvg(d => d.NaturalGasFlow),
            HotBlastSteamFlow = SafeAvg(d => d.HotBlastSteamFlow)
        };

        double? SafeAvg(Func<AvgDataPerFurnance, double?> selector)
        {
            if (data.Count == 0)
                return null;

            var vals = data.Select(selector).Where(v => v.HasValue).Select(v => v!.Value).ToList();
            if (vals.Count == 0)
                return null;

            return vals.Average();
        }
    }

    private double CalculateOreLoad(List<Charge>? charges)
    {
        if (charges == null || charges.Count == 0)
            return 0;

        var oreTypes = new[] { MaterialType.Agglomerate, MaterialType.Pellets, MaterialType.MetalAdditives };
        var cokeTypes = new[] { MaterialType.Fuel };

        var oreMaterialCodes = _materials
            .Where(m => oreTypes.Contains(m.MaterialType))
            .Select(m => m.Code)
            .ToHashSet();

        var cokeMaterialCodes = _materials
            .Where(m => cokeTypes.Contains(m.MaterialType))
            .Select(m => m.Code)
            .ToHashSet();

        var oreWeight = charges
            .Where(c => oreMaterialCodes.Contains(c.MaterialCode))
            .Sum(c => c.Weight);

        var cokeWeight = charges
            .Where(c => cokeMaterialCodes.Contains(c.MaterialCode))
            .Sum(c => c.Weight);

        if (cokeWeight == 0) return 0;

        return oreWeight / cokeWeight;
    }

    private double GetBulkDensity(Material material)
    {
        var bulkMass = _nsi.BulkMassOkat;

        if (material.MaterialType == MaterialType.Fuel)
            bulkMass = _nsi.BulkMassKoks;

        if (material.MaterialType == MaterialType.Agglomerate)
            bulkMass = _nsi.BulkMassAglo;

        if (material.MaterialType == MaterialType.Pellets)
            bulkMass = _nsi.BulkMassOkat;

        return bulkMass;
    }

    private static double GetFurnaceVolume(Furnance furnace)
    {
        return 0.85 * furnace.VPol;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var furnaces = await context.Furnances
            .OrderBy(x => x.FurnanceNumber)
            .Take(1) // Здесь считаем только для одной печи
            .ToListAsync(cancellationToken: cancellationToken);

        foreach (var pech in furnaces)
        {
            await ProcessData(pech);
        }
    }
}