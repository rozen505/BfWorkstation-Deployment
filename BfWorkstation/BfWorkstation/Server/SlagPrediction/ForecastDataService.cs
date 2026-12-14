using System.Data;
using CommonServices.DbContexts;
using CommonServices.NpgDbEntities;
using Microsoft.EntityFrameworkCore;

namespace Server.SlagPrediction;

public sealed class ForecastDataService(NpgContext context, SlagPredictionInputFactory inputFactory)
{
    public static readonly string[] Oxides = ["CaO", "SiO2", "Al2O3", "MgO"];

    public async Task<ForecastSourceInfo> GetSourceAsync(CancellationToken token)
    {
        var releases = await context.CastIronOutputs.AsNoTracking().GroupBy(x => x.FurnanceNumber)
            .Select(x => new { FurnaceId = x.Key, Count = x.Count(), From = x.Min(r => r.StartedAt), To = x.Max(r => r.StartedAt) })
            .OrderBy(x => x.FurnaceId).ToListAsync(token);
        var analyses = await context.SlagOutputs.AsNoTracking().GroupBy(x => x.FurnanceNumber)
            .Select(x => new { FurnaceId = x.Key, Count = x.Count() }).ToDictionaryAsync(x => x.FurnaceId, x => x.Count, token);
        var prepared = await context.SiPredictions.AsNoTracking().Select(x => new { x.FurnaceId, x.DateBeg }).Distinct()
            .GroupBy(x => x.FurnaceId).Select(x => new { FurnaceId = x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.FurnaceId, x => x.Count, token);
        return new ForecastSourceInfo(releases.Select(x => new FurnaceDataInfo(x.FurnaceId, $"Печь №{x.FurnaceId}",
            x.Count, analyses.GetValueOrDefault(x.FurnaceId), prepared.GetValueOrDefault(x.FurnaceId), x.From, x.To)).ToList(),
            "release_end", "retrospective_lab_history_without_lab_arrival_timestamps", DateTimeOffset.UtcNow);
    }

    public async Task<(IReadOnlyList<PreparedRelease> Rows, int Total)> GetRowsAsync(
        int furnaceId, DateTime? from, DateTime? to, int offset, int count, CancellationToken token)
    {
        ValidateRange(from, to);
        return await context.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, token);
            await context.Database.ExecuteSqlRawAsync("SET TRANSACTION READ ONLY", token);
            var query = context.CastIronOutputs.AsNoTracking().Where(x => x.FurnanceNumber == furnaceId);
            if (from.HasValue) { var date = WallClock(from.Value); query = query.Where(x => x.StartedAt >= date); }
            if (to.HasValue) { var date = WallClock(to.Value); query = query.Where(x => x.StartedAt < date); }
            var total = await query.CountAsync(token);
            var releases = await query.OrderByDescending(x => x.StartedAt).ThenByDescending(x => x.OutputNumber)
                .Skip(offset).Take(count).ToListAsync(token);
            if (releases.Count == 0) { await transaction.CommitAsync(token); return ((IReadOnlyList<PreparedRelease>)Array.Empty<PreparedRelease>(), total); }
            var dates = releases.Select(x => WallClock(x.StartedAt)).ToArray();
            var min = dates.Min(); var max = dates.Max();
            var actual = await context.SlagOutputs.AsNoTracking()
                .Where(x => x.FurnanceNumber == furnaceId && x.StartedAt >= min && x.StartedAt <= max)
                .ToListAsync(token);
            var inputs = await inputFactory.BuildManyAsync(furnaceId, dates, token);
            var legacy = await inputFactory.BuildManyAsync(furnaceId, dates, token, "legacy_export_material_rows_v1");
            var lower = min.AddSeconds(-1); var upper = max.AddSeconds(1);
            var turnovers = await context.SiPredictions.AsNoTracking()
                .Where(x => x.FurnaceId == furnaceId && x.DateBeg >= lower && x.DateBeg <= upper)
                .Select(x => new { x.DateBeg, x.Oborot }).Distinct().ToListAsync(token);
            var rows = new List<PreparedRelease>();
            foreach (var release in releases)
            {
                var date = WallClock(release.StartedAt);
                if (!inputs.TryGetValue(date, out var input)) continue;
                var lab = actual.FirstOrDefault(x => x.StartedAt == release.StartedAt && x.OutputNumber == release.OutputNumber);
                var missing = Enumerable.Range(1, 7).Except(turnovers
                    .Where(x => Math.Abs((WallClock(x.DateBeg) - date).TotalSeconds) <= 1).Select(x => x.Oborot)).ToArray();
                rows.Add(new PreparedRelease(furnaceId, release.OutputNumber, date, WallClock(release.StoppedAt), input,
                    new Dictionary<string, double?> { ["CaO"] = lab?.CaO, ["SiO2"] = lab?.SiO2, ["Al2O3"] = lab?.Al2O3, ["MgO"] = lab?.MgO }, missing, legacy[date]));
            }
            await transaction.CommitAsync(token);
            return ((IReadOnlyList<PreparedRelease>)rows, total);
        });
    }

    public static void ValidateRange(DateTime? from, DateTime? to)
    {
        if (from.HasValue && to.HasValue && WallClock(from.Value) >= WallClock(to.Value))
            throw new ArgumentException("Начало периода должно быть раньше конца.");
    }
    public static DateTime WallClock(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Unspecified);
}
