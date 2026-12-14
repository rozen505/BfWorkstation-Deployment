using System.Threading.Channels;
using PredictionCalculator.Services;

namespace Server.SlagPrediction;

public sealed class ModelRebuildCoordinator(IServiceScopeFactory scopes, ForecastStateStore store,
    ForecastModelService models, ILogger<ModelRebuildCoordinator> logger) : BackgroundService
{
    private readonly Channel<string> _queue = Channel.CreateUnbounded<string>(new UnboundedChannelOptions { SingleReader = true });

    public RebuildJob Enqueue(RebuildRequest request)
    {
        ForecastDataService.ValidateRange(request.From, request.To);
        var job = store.CreateJob(request);
        _queue.Writer.TryWrite(job.Id);
        return job;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var id in _queue.Reader.ReadAllAsync(stoppingToken))
        {
            try { await RebuildAsync(id, stoppingToken); }
            catch (Exception ex)
            {
                logger.LogError(ex, "Slag model rebuild {JobId} failed", id);
                store.UpdateJob(id, stoppingToken.IsCancellationRequested ? "interrupted" : "failed", store.GetJob(id)!.Progress,
                    stoppingToken.IsCancellationRequested ? "Сервер остановлен. Задание прервано." : "Перестройка завершилась с ошибкой.",
                    job => { job.Status = stoppingToken.IsCancellationRequested ? "interrupted" : "failed";
                        job.Error = ex is HttpRequestException or TaskCanceledException ? "Сервис модели недоступен или превышено время ожидания." : ex.Message;
                        job.FinishedAtUtc = DateTimeOffset.UtcNow; });
            }
        }
    }

    private async Task RebuildAsync(string id, CancellationToken token)
    {
        var request = store.GetJob(id)!.Request;
        using var scope = scopes.CreateScope();
        var data = scope.ServiceProvider.GetRequiredService<ForecastDataService>();
        var api = scope.ServiceProvider.GetRequiredService<SlagPredictionApiClient>();
        store.UpdateJob(id, "snapshot", 5, "Чтение выпусков и анализов в согласованном снимке БД.", j => j.Status = "running");
        var (raw, total) = await data.GetRowsAsync(request.FurnaceId, request.From, request.To, 0, request.MaxReleases, token);
        var rows = raw.ToList();
        if (request.RecalculateInputs)
        {
            var calculation = scope.ServiceProvider.GetRequiredService<SiPredictionsService>();
            for (var i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                var burden = await calculation.CalculateReleaseAsync(row.FurnaceId, row.DateBeg, row.DateEnd, token);
                SlagPredictionInputFactory.ReplaceBurden(row.Input, burden);
                if (row.LegacyInput is not null)
                    SlagPredictionInputFactory.ReplaceBurden(row.LegacyInput, burden, "legacy_export_material_rows_v1");
                rows[i] = row with { MissingTurnovers = Enumerable.Range(1, 7).Except(burden.Select(x => x.Oborot)).ToArray() };
                if (i % 25 == 0 || i == rows.Count - 1)
                    store.UpdateJob(id, "preparing", 10 + 15 * (i + 1) / rows.Count, $"Расчёт шихты в C#: {i + 1} / {rows.Count}.");
            }
        }
        var usable = rows.Where(x => x.InputsReady && x.HasTargets).OrderBy(x => x.DateBeg).ToArray();
        store.SaveJobArtifact(id, "snapshot.json", usable.Select(x => new TrainingRecord(x.Input, x.Actual)));
        store.SaveJobArtifact(id, "source.json", new { request, total, selected = rows.Count, usable = usable.Length,
            rejectedIncomplete = rows.Count - usable.Length, inputAnchor = "release_end",
            historyAvailability = "retrospective_lab_history_without_lab_arrival_timestamps" });
        store.UpdateJob(id, "preparing", 25, $"Подготовлено {usable.Length} выпусков из {rows.Count}; всего в периоде {total}. Снимок сохранён.");
        if (usable.Length < 150) throw new InvalidOperationException("Нужно не менее 150 выпусков с семью оборотами и четырьмя анализами. Расширьте период.");
        var split = (int)(usable.Length * 0.8);
        var training = usable.Take(split).ToArray();
        var validation = usable.Skip(split).ToArray();
        var current = await models.CurrentAsync(request.FurnaceId, token);
        var version = $"slag-f{request.FurnaceId}-{id}";
        store.UpdateJob(id, "training", 35, $"Обучение на {training.Length} ранних выпусках; {validation.Length} поздних отложены для проверки.");
        await api.TrainAsync(new ModelTrainRequest(version + "-validation", request.FurnaceId, "v1_plus_central",
            training.Select(x => new TrainingRecord(x.Input, x.Actual)).ToArray()), token);
        store.UpdateJob(id, "validating", 60, "Расчёт MAE/RMSE на более позднем периоде без перемешивания дат.");
        var candidate = await PredictAsync(api, validation, version + "-validation", token);
        var incumbent = current is null ? null : await PredictAsync(api, validation, current.Version, token, current.Info);
        var report = ModelAcceptance.Evaluate(validation, candidate, incumbent, current?.Info);
        store.SaveJobArtifact(id, "acceptance.json", report);
        store.UpdateJob(id, "final_fit", 75, report.Accepted ? "Проверка пройдена. Сборка итогового артефакта." :
            "Автоматическая замена отклонена. Итоговая модель будет сохранена как кандидат.", j => j.Report = report);
        var info = await api.TrainAsync(new ModelTrainRequest(version, request.FurnaceId, "v1_plus_central",
            usable.Select(x => new TrainingRecord(x.Input, x.Actual)).ToArray(),
            ModelAcceptance.ErrorQuantiles(validation, candidate, 0.8), ModelAcceptance.ErrorQuantiles(validation, candidate, 0.9),
            new Dictionary<string, string> { ["validation_from"] = validation[0].DateBeg.ToString("O"),
                ["validation_to"] = validation[^1].DateBeg.ToString("O"), ["input_anchor"] = "release_end",
                ["interval_calibration"] = "temporal_holdout_empirical_errors", ["input_schema"] = "turnover_totals_v1" }), token);
        if (info.FurnaceId != request.FurnaceId) throw new InvalidOperationException("Артефакт относится к другой печи.");
        var activate = report.Accepted && request.ActivateIfAccepted;
        store.UpdateJob(id, "activating", 90, activate ? "Обновление указателя проверенной модели." : "Сохранение кандидата без включения.",
            job => job.CandidateVersion = version);
        if (activate) store.SetModel(request.FurnaceId, info, current?.Version, compareCurrent: true);
        store.UpdateJob(id, "completed", 100, activate ? "Модель принята и включена. Предыдущая версия сохранена для отката." :
            "Кандидат сохранён; действующая модель сохранена.", job =>
            { job.Status = "completed"; job.CandidateVersion = version; job.Activated = activate; job.FinishedAtUtc = DateTimeOffset.UtcNow; });
    }

    private static async Task<IReadOnlyList<SlagPredictionResult>> PredictAsync(SlagPredictionApiClient api,
        IReadOnlyList<PreparedRelease> rows, string version, CancellationToken token, ModelInfo? info = null)
    {
        var result = new List<SlagPredictionResult>();
        foreach (var batch in rows.Chunk(500))
            result.AddRange((await api.PredictAsync(batch.Select(x => info is null ? x.Input : x.ForModel(info)).ToArray(), token, version)).Records);
        if (result.Count != rows.Count || result.Where((p, i) => p.DateBeg != rows[i].DateBeg || p.ModelVersion != version).Any())
            throw new InvalidOperationException("Ответ сервиса модели не соответствует снимку проверки.");
        return result;
    }
}
