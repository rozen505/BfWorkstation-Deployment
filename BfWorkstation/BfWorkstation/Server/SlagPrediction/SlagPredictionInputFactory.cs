using CommonServices.DbContexts;
using CommonServices.NpgDbEntities;
using Microsoft.EntityFrameworkCore;

namespace Server.SlagPrediction;

public sealed class SlagPredictionInputFactory(NpgContext context)
{
    public async Task<SlagPredictionInput> BuildAsync(
        int furnaceId,
        DateTime dateBeg,
        CancellationToken cancellationToken = default,
        string inputSchema = "turnover_totals_v1")
    {
        var databaseDateBeg = DateTime.SpecifyKind(dateBeg, DateTimeKind.Unspecified);
        var releases = await context.CastIronOutputs
            .AsNoTracking()
            .Where(x => x.FurnanceNumber == furnaceId && x.StartedAt <= databaseDateBeg)
            .OrderByDescending(x => x.StartedAt)
            .Take(4)
            .ToListAsync(cancellationToken);

        if (releases.Count == 0 || releases[0].StartedAt != databaseDateBeg)
        {
            throw new SlagPredictionInputException(
                $"Release {databaseDateBeg:O} for furnace {furnaceId} was not found.");
        }

        var minHistoryDate = releases.Min(x => x.StartedAt);
        var outputNumbers = releases.Select(x => x.OutputNumber).ToHashSet();
        var slagHistory = await context.SlagOutputs
            .AsNoTracking()
            .Where(x =>
                x.FurnanceNumber == furnaceId &&
                x.StartedAt >= minHistoryDate &&
                x.StartedAt < databaseDateBeg &&
                outputNumbers.Contains(x.OutputNumber))
            .ToListAsync(cancellationToken);

        var burdenRows = await context.SiPredictions
            .AsNoTracking()
            .Where(x =>
                x.FurnaceId == furnaceId &&
                x.DateBeg >= databaseDateBeg.AddSeconds(-1) &&
                x.DateBeg <= databaseDateBeg.AddSeconds(1))
            .ToListAsync(cancellationToken);

        return Assemble(databaseDateBeg, releases, slagHistory, burdenRows, inputSchema);
    }

    public async Task<IReadOnlyDictionary<DateTime, SlagPredictionInput>> BuildManyAsync(
        int furnaceId,
        IReadOnlyList<DateTime> dates,
        CancellationToken cancellationToken = default,
        string inputSchema = "turnover_totals_v1")
    {
        if (dates.Count == 0) return new Dictionary<DateTime, SlagPredictionInput>();
        var normalized = dates.Select(x => DateTime.SpecifyKind(x, DateTimeKind.Unspecified)).Distinct().Order().ToArray();
        var min = normalized[0];
        var max = normalized[^1];
        var previous = await context.CastIronOutputs.AsNoTracking()
            .Where(x => x.FurnanceNumber == furnaceId && x.StartedAt < min)
            .OrderByDescending(x => x.StartedAt).Take(3).ToListAsync(cancellationToken);
        var releases = await context.CastIronOutputs.AsNoTracking()
            .Where(x => x.FurnanceNumber == furnaceId && x.StartedAt >= min && x.StartedAt <= max)
            .ToListAsync(cancellationToken);
        releases.AddRange(previous);
        releases = releases.OrderByDescending(x => x.StartedAt).ToList();
        var historyMin = releases.Count > 0 ? releases.Min(x => x.StartedAt) : min;
        var slagHistory = await context.SlagOutputs.AsNoTracking()
            .Where(x => x.FurnanceNumber == furnaceId && x.StartedAt >= historyMin && x.StartedAt < max)
            .ToListAsync(cancellationToken);
        var lower = min.AddSeconds(-1);
        var upper = max.AddSeconds(1);
        var burdenRows = await context.SiPredictions.AsNoTracking()
            .Where(x => x.FurnaceId == furnaceId && x.DateBeg >= lower && x.DateBeg <= upper)
            .ToListAsync(cancellationToken);
        var burdenByDate = burdenRows.GroupBy(x => DateTime.SpecifyKind(x.DateBeg, DateTimeKind.Unspecified))
            .ToDictionary(x => x.Key, x => x.ToList());
        var result = new Dictionary<DateTime, SlagPredictionInput>();
        foreach (var date in normalized)
        {
            var history = releases.Where(x => x.StartedAt <= date).Take(4).ToList();
            if (history.Count == 0 || history[0].StartedAt != date) continue;
            var rows = burdenByDate.Where(x => Math.Abs((x.Key - date).TotalSeconds) <= 1)
                .SelectMany(x => x.Value).ToList();
            result[date] = Assemble(date, history, slagHistory, rows, inputSchema);
        }
        return result;
    }

    private static SlagPredictionInput Assemble(
        DateTime databaseDateBeg,
        IReadOnlyList<CastIronOutput> releases,
        IReadOnlyList<SlagOutput> slagHistory,
        IReadOnlyList<SiPrediction> burdenRows, string inputSchema)
    {
        var input = new SlagPredictionInput
        {
            DateBeg = databaseDateBeg,
            Interval1 = CalculateInterval(releases, 0),
            Interval2 = CalculateInterval(releases, 1),
            Interval3 = CalculateInterval(releases, 2)
        };

        SetHistory(input, releases, slagHistory, historyIndex: 1, lag: 2);
        SetHistory(input, releases, slagHistory, historyIndex: 2, lag: 3);
        SetHistory(input, releases, slagHistory, historyIndex: 3, lag: 4);

        if (inputSchema == "legacy_export_material_rows_v1")
        {
            // ExportController wrote 28 material rows first, then separate *_Mass_* totals.
            // The original v3 artifact consumed the first seven material rows under *_1..7.
            ApplyLegacyBurden(input, burdenRows);
            return input;
        }
        if (inputSchema != "turnover_totals_v1") throw new ArgumentException("Unknown input schema.");

        var burdenByTurnover = burdenRows
            .GroupBy(x => x.Oborot)
            .ToDictionary(
                group => group.Key,
                group => new BurdenOxides(
                    group.Sum(x => x.CaOMass),
                    group.Sum(x => x.SiO2Mass),
                    group.Sum(x => x.Al2O3Mass),
                    group.Sum(x => x.MgOMass)));

        SetBurden(input, burdenByTurnover, 1);
        SetBurden(input, burdenByTurnover, 2);
        SetBurden(input, burdenByTurnover, 3);
        SetBurden(input, burdenByTurnover, 4);
        SetBurden(input, burdenByTurnover, 5);
        SetBurden(input, burdenByTurnover, 6);
        SetBurden(input, burdenByTurnover, 7);

        return input;
    }

    private static double? CalculateInterval(IReadOnlyList<CastIronOutput> releases, int index)
    {
        if (index + 1 >= releases.Count)
        {
            return null;
        }

        return (releases[index].StartedAt - releases[index + 1].StoppedAt).TotalMinutes;
    }

    public static void ReplaceBurden(SlagPredictionInput input, IReadOnlyList<SiPrediction> rows,
        string inputSchema = "turnover_totals_v1")
    {
        if (inputSchema == "legacy_export_material_rows_v1") { ApplyLegacyBurden(input, rows); return; }
        var burden = rows.GroupBy(x => x.Oborot).ToDictionary(g => g.Key,
            g => new BurdenOxides(g.Sum(x => x.CaOMass), g.Sum(x => x.SiO2Mass), g.Sum(x => x.Al2O3Mass), g.Sum(x => x.MgOMass)));
        for (var turnover = 1; turnover <= 7; turnover++) SetBurden(input, burden, turnover);
    }

    private static void ApplyLegacyBurden(SlagPredictionInput input, IReadOnlyList<SiPrediction> rows)
    {
        var ordered = rows.OrderBy(x => x.Oborot).ThenBy(x => x.MaterialType, StringComparer.Ordinal).Take(7).ToArray();
        var legacy = ordered.Select((row, index) => new { index, row }).ToDictionary(x => x.index + 1,
            x => new BurdenOxides(Math.Round(x.row.CaOMass, 2), Math.Round(x.row.SiO2Mass, 2),
                Math.Round(x.row.Al2O3Mass, 2), Math.Round(x.row.MgOMass, 2)));
        for (var slot = 1; slot <= 7; slot++) SetBurden(input, legacy, slot);
    }

    private static void SetHistory(
        SlagPredictionInput input,
        IReadOnlyList<CastIronOutput> releases,
        IReadOnlyList<SlagOutput> slagHistory,
        int historyIndex,
        int lag)
    {
        if (historyIndex >= releases.Count)
        {
            SetHistoryValues(input, lag, null);
            return;
        }

        var release = releases[historyIndex];
        var slag = slagHistory.FirstOrDefault(x =>
            x.OutputNumber == release.OutputNumber && x.StartedAt == release.StartedAt);
        var completeSlag = slag is not null &&
                           slag.CaO.HasValue &&
                           slag.SiO2.HasValue &&
                           slag.Al2O3.HasValue &&
                           slag.MgO.HasValue
            ? slag
            : null;
        SetHistoryValues(input, lag, completeSlag);
    }

    private static void SetHistoryValues(SlagPredictionInput input, int lag, SlagOutput? slag)
    {
        var exists = slag is null ? 0 : 1;
        switch (lag)
        {
            case 2:
                input.Exist1 = exists;
                input.LabCaO2 = slag?.CaO;
                input.LabSiO22 = slag?.SiO2;
                input.LabAl2O32 = slag?.Al2O3;
                input.LabMgO2 = slag?.MgO;
                break;
            case 3:
                input.Exist2 = exists;
                input.LabCaO3 = slag?.CaO;
                input.LabSiO23 = slag?.SiO2;
                input.LabAl2O33 = slag?.Al2O3;
                input.LabMgO3 = slag?.MgO;
                break;
            case 4:
                input.Exist3 = exists;
                input.LabCaO4 = slag?.CaO;
                input.LabSiO24 = slag?.SiO2;
                input.LabAl2O34 = slag?.Al2O3;
                input.LabMgO4 = slag?.MgO;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(lag));
        }
    }

    private static void SetBurden(
        SlagPredictionInput input,
        IReadOnlyDictionary<int, BurdenOxides> burdenByTurnover,
        int turnover)
    {
        burdenByTurnover.TryGetValue(turnover, out var burden);
        burden ??= new BurdenOxides(null, null, null, null);
        switch (turnover)
        {
            case 1:
                input.CaO1 = burden.CaO;
                input.SiO21 = burden.SiO2;
                input.Al2O31 = burden.Al2O3;
                input.MgO1 = burden.MgO;
                break;
            case 2:
                input.CaO2 = burden.CaO;
                input.SiO22 = burden.SiO2;
                input.Al2O32 = burden.Al2O3;
                input.MgO2 = burden.MgO;
                break;
            case 3:
                input.CaO3 = burden.CaO;
                input.SiO23 = burden.SiO2;
                input.Al2O33 = burden.Al2O3;
                input.MgO3 = burden.MgO;
                break;
            case 4:
                input.CaO4 = burden.CaO;
                input.SiO24 = burden.SiO2;
                input.Al2O34 = burden.Al2O3;
                input.MgO4 = burden.MgO;
                break;
            case 5:
                input.CaO5 = burden.CaO;
                input.SiO25 = burden.SiO2;
                input.Al2O35 = burden.Al2O3;
                input.MgO5 = burden.MgO;
                break;
            case 6:
                input.CaO6 = burden.CaO;
                input.SiO26 = burden.SiO2;
                input.Al2O36 = burden.Al2O3;
                input.MgO6 = burden.MgO;
                break;
            case 7:
                input.CaO7 = burden.CaO;
                input.SiO27 = burden.SiO2;
                input.Al2O37 = burden.Al2O3;
                input.MgO7 = burden.MgO;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(turnover));
        }
    }

    private sealed record BurdenOxides(double? CaO, double? SiO2, double? Al2O3, double? MgO);
}

public sealed class SlagPredictionInputException(string message) : Exception(message);
