using CommonServices.DbContexts;
using CommonServices.NpgDbEntities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Primitives;
using System.Text;

namespace Server.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class ExportController(NpgContext context) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Asutp(int furnaceId, int outputsCount)
    {
        var outputLines = new List<string> { "DateBeg;Si;" };

        var groupedOutputs = await context.AsutpPredictions
            .Where(x => x.FurnaceId == furnaceId)
            .GroupBy(x => x.DateBeg)
            .Select(x => new
            {
                Date = x.Key,
                predictions = x.Select(p => new
                {
                    p.Oborot,
                    p.DateBeg,
                    p.OreLoad,
                    p.BlastTemperature,
                    p.NaturalGasFlow,
                    p.BlastFlowRate,
                    p.GasSharePercent,
                    p.HearthGasOutput,
                    p.HeatIndex
                })
                .OrderBy(x => x.Oborot)
                .ToList()
            })
            .Take(outputsCount)
            .OrderBy(x => x.Date)
            .ToListAsync();

        // [Si] values
        var castIronOutputs = await context.CastIronOutputs
            .Where(x => x.FurnanceNumber == furnaceId)
            .Where(x => groupedOutputs.Select(p => p.Date).Contains(x.StartedAt))
            .ToListAsync();

        // Добавляем количество заголовков столько же сколько и выпусков
        for (var index = 0; index < groupedOutputs[0].predictions.Count; index++)
        {
            outputLines[0] += $"OreLoad_{index + 1};" +
                              $"BlastTemperature_{index + 1};" +
                              $"NaturalGasFlow_{index + 1};" +
                              $"BlastFlowRate_{index + 1};" +
                              $"GasSharePercent_{index + 1};" +
                              $"HearthGasOutput_{index + 1};" +
                              $"HeatIndex_{index + 1};";
        }


        foreach (var outputs in groupedOutputs)
        {
            var castIronOutput = castIronOutputs.First(x => x.StartedAt == outputs.Date);

            if (castIronOutput?.Si == null)
            {
                continue;
            }

            var lineBuilder = new StringBuilder();
            lineBuilder.Append(outputs.Date + ";" + castIronOutput.Si + ";");

            foreach (var output in outputs.predictions)
            {
                lineBuilder.Append($"{Math.Round(output.OreLoad, 2)};" +
                                   $"{Math.Round(output.BlastTemperature, 1)};" +
                                   $"{Math.Round(output.NaturalGasFlow, 1)};" +
                                   $"{Math.Round(output.BlastFlowRate, 1)};" +
                                   $"{Math.Round(output.GasSharePercent, 2)};" +
                                   $"{Math.Round(output.HearthGasOutput, 1)};" +
                                   $"{Math.Round(output.HeatIndex)};");
            }

            outputLines.Add(lineBuilder.ToString());
            lineBuilder.Clear();
        }

        var outputCsv = string.Join(Environment.NewLine, outputLines);
        var bytes = Encoding.UTF8.GetBytes(outputCsv);

        return File(bytes, "text/csv", $"asutp_{outputsCount}_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
    }

    [HttpPost]
    public async Task<IActionResult> Osnovnost(int furnaceId, int outputsCount)
    {
        var outputLines = new List<string> { "DateBeg;Si;Si2;Si3;Si4;interval_1;interval_2;interval_3;exist_1;exist_2;exist_3;sum_major;sum_minor;" };

        //for (var index = 0; index < 9; index++)
        //{
        //    outputLines[0] += $"OreLoad_{index};" +
        //        $"BlastTemperature_{index};" +
        //        $"NaturalGasFlow_{index};" +
        //        $"BlastFlowRate_{index};" +
        //        $"GasSharePercent_{index};" +
        //        $"HearthGasOutput_{index};" +
        //        $"HeatIndex_{index};";
        //}

        for (var index = 0; index < 4; index++)
        {
            outputLines[0] += $"lab_CaO_{index + 1};" +
                              $"lab_SiO2_{index + 1};" +
                              $"lab_Al2O3_{index + 1};" +
                              $"lab_MgO_{index + 1};";
        }

        var groupedOutputs = await context.SiPredictions
            .Where(x => x.FurnaceId == furnaceId)
            .GroupBy(x => x.DateBeg)
            .Select(x => new
            {
                Date = x.Key,
                predictions = x.Select(p => new
                {
                    p.Oborot,
                    p.DateBeg,
                    p.Mass,
                    p.MaterialType,
                    p.FeMass,
                    p.CaOMass,
                    p.SiO2Mass,
                    p.Al2O3Mass,
                    p.MgOMass
                })
                .OrderBy(x => x.Oborot)
                .ThenBy(x => x.MaterialType)
                .ToList()
            })
            .Take(outputsCount)
            .OrderBy(x => x.Date)
            .ToListAsync();

        var asutps = await context.AsutpPredictions
            .Where(x => x.FurnaceId == furnaceId)
            .GroupBy(x => x.DateBeg)
            .Select(x => new
            {
                Date = x.Key,
                predictions = x.Select(p => new
                {
                    p.Oborot,
                    p.DateBeg,
                    p.OreLoad,
                    p.BlastTemperature,
                    p.NaturalGasFlow,
                    p.BlastFlowRate,
                    p.GasSharePercent,
                    p.HearthGasOutput,
                    p.HeatIndex
                })
                .OrderBy(x => x.Oborot)
                .ToList()
            })
            .Take(outputsCount)
            .OrderBy(x => x.Date)
            .ToListAsync();

        var minDate = groupedOutputs.Min(p => p.Date);
        var maxDate = groupedOutputs.Max(p => p.Date);

        // [Si] values
        var castIronOutputs = await context.CastIronOutputs
            .Where(x => x.FurnanceNumber == furnaceId)
            .Where(x => x.StartedAt >= minDate && x.StartedAt <= maxDate)
            .ToListAsync();

        // slag values
        var slagOutputs = await context.SlagOutputs
            .Where(x => x.FurnanceNumber == furnaceId)
            .Where(x => x.StartedAt >= minDate && x.StartedAt <= maxDate)
            .ToListAsync();

        // Добавляем количество заголовков столько же сколько и выпусков
        for (var index = 0; index < groupedOutputs[0].predictions.Count; index++)
        {
            outputLines[0] += $"Fe_{index + 1};" +
                $"CaO_{index + 1};" +
                $"SiO2_{index + 1};" +
                $"Al2O3_{index + 1};" +
                $"MgO_{index + 1};";
        }

        for (var index = 0; index < 7; index++)
        {
            outputLines[0] += $"Fe_{index + 1};CaO_Mass_{index + 1};SiO2_Mass_{index + 1};Al2O3_Mass_{index + 1};MgO_Mass_{index + 1};";
        }

        foreach (var outputs in groupedOutputs)
        {
            if (outputs.predictions.Count < 28) continue;

            // Текущий выпуск + 3 предыдущих
            var currentCastIrons = castIronOutputs
                .Where(x => x.StartedAt <= outputs.Date)
                .OrderByDescending(x => x.StartedAt)
                .Take(4)
                .ToList();

            if (currentCastIrons.Count < 4) continue;

            //var asutp = asutps.FirstOrDefault(x => x.Date == outputs.Date);

            //if (asutp == null || asutp.predictions.Count < 9)
            //    continue;

            // Интервалы между выпусками
            List<double> intervals = Enumerable.Repeat(0, 3)
                .Select(x => (double)x)
                .ToList();

            for (int i = 0; i < currentCastIrons.Count - 1; i++)
            {
                var interval = (currentCastIrons[i].StartedAt - currentCastIrons[i + 1].StoppedAt).TotalMinutes;
                intervals[i] = interval;
            }

            List<SlagOutput?> lastSlags = [];

            for (int i = 0; i < currentCastIrons.Count; i++)
            {
                var slagOutput = slagOutputs
                    .FirstOrDefault(x => x.OutputNumber == currentCastIrons[i].OutputNumber
                        && x.StartedAt == currentCastIrons[i].StartedAt);

                lastSlags.Add(slagOutput);
            }

            var currentSlag = slagOutputs
                    .FirstOrDefault(x => x.OutputNumber == currentCastIrons[0].OutputNumber
                        && x.StartedAt == currentCastIrons[0].StartedAt);

            if (currentSlag?.CaO == null
                || currentSlag?.SiO2 == null
                || currentSlag?.Al2O3 == null
                || currentSlag?.MgO == null)
            {
                continue;
            }

            if (currentCastIrons[0]?.Si == null)
            {
                continue;
            }

            var lineBuilder = new StringBuilder();
            lineBuilder.Append(outputs.Date + ";");

            foreach (var i in currentCastIrons)
            {
                lineBuilder.Append(i.Si + ";");
            }

            foreach (var i in intervals)
            {
                lineBuilder.Append(i + ";");
            }

            // exist
            for (int i = 1; i < lastSlags.Count; i++)
            {
                lineBuilder.Append(lastSlags[i] == null ? "0;" : "1;");
            }

            var sumMajor = currentSlag?.CaO 
                + currentSlag?.SiO2
                + currentSlag?.Al2O3
                + currentSlag?.MgO;

            var sumMinor = currentSlag?.FeO ?? 0
                + currentSlag?.MnO ?? 0
                + currentSlag?.S ?? 0
                + currentSlag?.TiO2 ?? 0;

            lineBuilder.Append($"{sumMajor};{sumMinor};");

            // asutp
            //foreach (var _asutp in asutp.predictions)
            //{
            //    lineBuilder.Append($"{Math.Round(_asutp.OreLoad, 2)};" +
            //                       $"{Math.Round(_asutp.BlastTemperature, 2)};" +
            //                       $"{Math.Round(_asutp.NaturalGasFlow, 2)};" +
            //                       $"{Math.Round(_asutp.BlastFlowRate, 2)};" +
            //                       $"{Math.Round(_asutp.GasSharePercent, 2)};" +
            //                       $"{Math.Round(_asutp.HearthGasOutput, 2)};" +
            //                       $"{Math.Round(_asutp.HeatIndex, 2)};");
            //}

            for (int i = 0; i < lastSlags.Count; i++)
            {
                //var caO = (lastSlags[i]?.CaO / sumMajor * 98.0) ?? 0;
                //var siO2 = (lastSlags[i]?.SiO2 / sumMajor * 98.0) ?? 0;
                //var al2O3 = (lastSlags[i]?.Al2O3 / sumMajor * 98.0) ?? 0;
                //var mgO = (lastSlags[i]?.MgO / sumMajor * 98.0) ?? 0;

                var caO = (lastSlags[i]?.CaO) ?? 0;
                var siO2 = (lastSlags[i]?.SiO2) ?? 0;
                var al2O3 = (lastSlags[i]?.Al2O3 ) ?? 0;
                var mgO = (lastSlags[i]?.MgO) ?? 0;

                lineBuilder.Append(caO + ";" + siO2 + ";" + al2O3 + ";" + mgO + ";");
            }

            foreach (var output in outputs.predictions)
            {
                //var sum = output.CaOMass + output.SiO2Mass + output.Al2O3Mass + output.MgOMass;
                //var caO = output.CaOMass * 100 / sum;
                //var siO2 = output.SiO2Mass * 100 / sum;
                //var al2O3 = output.Al2O3Mass * 100 / sum;
                //var mgO = output.MgOMass * 100 / sum;

                lineBuilder.Append($"{Math.Round(output.FeMass, 2)};" +
                    $"{Math.Round(output.CaOMass, 2)};" +
                    $"{Math.Round(output.SiO2Mass, 2)};" +
                    $"{Math.Round(output.Al2O3Mass, 2)};" +
                    $"{Math.Round(output.MgOMass, 2)};");
            }

            var oborots = outputs.predictions
                .GroupBy(x => x.Oborot)
                .Select(x => new
                {
                    Oborot = x.Key,
                    FeMass = x.Sum(p => p.FeMass),
                    CaOMass = x.Sum(p => p.CaOMass),
                    SiO2Mass = x.Sum(p => p.SiO2Mass),
                    Al2O3Mass = x.Sum(p => p.Al2O3Mass),
                    MgOMass = x.Sum(p => p.MgOMass)
                })
                .OrderBy(x => x.Oborot)
                .ToList();

            foreach (var oborot in oborots)
            {
                lineBuilder.Append(
                    $"{Math.Round(oborot.FeMass, 2)};" +
                    $"{Math.Round(oborot.CaOMass, 2)};" +
                    $"{Math.Round(oborot.SiO2Mass, 2)};" +
                    $"{Math.Round(oborot.Al2O3Mass, 2)};" +
                    $"{Math.Round(oborot.MgOMass, 2)};");
            }

            outputLines.Add(lineBuilder.ToString());
            lineBuilder.Clear();
        }

        var outputCsv = string.Join(Environment.NewLine, outputLines);
        var bytes = Encoding.UTF8.GetBytes(outputCsv);

        return File(bytes, "text/csv", $"prediction_{outputsCount}_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
    }
}