namespace Server.SlagPrediction;

public sealed class ForecastModelService(IServiceScopeFactory scopes, ForecastStateStore store)
{
    private readonly SemaphoreSlim _initialization = new(1);
    private bool _initialized;

    public async Task<ModelSelection?> CurrentAsync(int furnaceId, CancellationToken token)
    {
        if (store.GetModel(furnaceId) is { } selected) return selected;
        await _initialization.WaitAsync(token);
        try
        {
            if (!_initialized)
            {
                using var scope = scopes.CreateScope();
                var info = await scope.ServiceProvider.GetRequiredService<SlagPredictionApiClient>().GetModelAsync(null, token);
                if (store.GetModel(info.FurnaceId) is null) store.SetModel(info.FurnaceId, info);
                _initialized = true;
            }
            return store.GetModel(furnaceId);
        }
        finally { _initialization.Release(); }
    }
}

public sealed class ForecastHistoryService(ForecastDataService data, ForecastModelService models,
    ForecastStateStore store, SlagPredictionApiClient api)
{
    public async Task<ForecastHistoryResponse> GetAsync(ForecastHistoryQuery query, CancellationToken token)
    {
        var (rows, total) = await data.GetRowsAsync(query.FurnaceId, query.From, query.To, query.Offset, query.Count, token);
        ModelSelection? model = null;
        string? error = null;
        try { model = await models.CurrentAsync(query.FurnaceId, token); }
        catch (Exception ex) when (ex is HttpRequestException or SlagPredictionApiException or TaskCanceledException)
        {
            if (token.IsCancellationRequested) throw;
            error = "Сервис модели недоступен. История и лабораторные анализы доступны.";
        }
        var predictions = new Dictionary<DateTime, CachedForecast>();
        if (model is not null)
        {
            var pending = new List<PreparedRelease>();
            foreach (var row in rows.Where(x => x.InputsReady))
            {
                var cached = store.ReadForecast(row.FurnaceId, row.DateBeg, model.Version, row.ForModel(model.Info));
                if (cached is not null) predictions[row.DateBeg] = cached;
                else pending.Add(row);
            }
            if (pending.Count > 0)
            {
                try
                {
                    var response = await api.PredictAsync(pending.Select(x => x.ForModel(model.Info)).ToArray(), token, model.Version);
                    foreach (var prediction in response.Records)
                    {
                        var row = pending.Single(x => x.DateBeg == prediction.DateBeg);
                        store.SaveForecast(query.FurnaceId, prediction, row.ForModel(model.Info));
                        predictions[row.DateBeg] = store.ReadForecast(row.FurnaceId, row.DateBeg, model.Version, row.ForModel(model.Info))!;
                    }
                }
                catch (Exception ex) when (ex is HttpRequestException or SlagPredictionApiException or TaskCanceledException)
                {
                    if (token.IsCancellationRequested) throw;
                    error = "Не удалось вычислить новые прогнозы. Сохранённые прогнозы и факты доступны.";
                }
            }
        }
        else if (error is null) error = "Для этой печи действующая модель ещё не выбрана.";
        return new ForecastHistoryResponse(rows.Select(row =>
        {
            predictions.TryGetValue(row.DateBeg, out var cached);
            return new ForecastRelease(row.FurnaceId, row.OutputNumber, row.DateBeg, row.DateEnd, row.InputsReady,
                row.MissingTurnovers, row.Actual, cached?.Prediction, cached?.ComputedAtUtc, "retrospective");
        }).ToList(), total, query.Offset, query.Count, model?.Version, error, DateTimeOffset.UtcNow);
    }
}
