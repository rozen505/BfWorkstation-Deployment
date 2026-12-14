using System.Globalization;

namespace Server.SlagPrediction;

public static class ModelAcceptance
{
    public static Dictionary<string, ComponentMetrics> Metrics(IReadOnlyList<PreparedRelease> rows,
        Func<int, string, double> prediction) => ForecastDataService.Oxides.ToDictionary(oxide => oxide, oxide =>
        {
            var errors = rows.Select((row, i) => prediction(i, oxide) - row.Actual[oxide]!.Value).ToArray();
            if (errors.Length == 0 || errors.Any(x => !double.IsFinite(x)))
                throw new InvalidOperationException("Проверка получила пустые или некорректные прогнозы.");
            return new ComponentMetrics(errors.Average(Math.Abs), Math.Sqrt(errors.Average(x => x * x)), errors.Length);
        });

    public static AcceptanceReport Evaluate(IReadOnlyList<PreparedRelease> validation,
        IReadOnlyList<SlagPredictionResult> candidate, IReadOnlyList<SlagPredictionResult>? incumbent,
        ModelInfo? incumbentInfo)
    {
        if (candidate.Count != validation.Count || (incumbent is not null && incumbent.Count != validation.Count))
            throw new InvalidOperationException("Число прогнозов не совпадает с проверочной выборкой.");
        var candidateMetrics = Metrics(validation, (i, oxide) => candidate[i].Components[oxide].Prediction);
        var oldMetrics = incumbent is null ? null : Metrics(validation, (i, oxide) => incumbent[i].Components[oxide].Prediction);
        var baseline = Metrics(validation, (i, oxide) => candidate[i].Components[oxide].Baseline);
        var reasons = new List<string>();
        var prospective = incumbentInfo is null || (DateTime.TryParse(incumbentInfo.TrainingEnd,
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var end) && validation[0].DateBeg > ForecastDataService.WallClock(end));
        if (!prospective) reasons.Add("Проверочный период пересекается с обучением действующей модели либо дата обучения неизвестна.");
        if (validation.Count < 30) reasons.Add("Для приёмки нужно не менее 30 выпусков в проверочном периоде.");
        var comparison = oldMetrics ?? baseline;
        if (candidateMetrics.Values.Average(x => x.Mae) >= comparison.Values.Average(x => x.Mae))
            reasons.Add("Средняя MAE не улучшилась относительно действующей модели (или прошлого анализа для первой модели).");
        foreach (var oxide in ForecastDataService.Oxides)
        {
            if (candidateMetrics[oxide].Mae > comparison[oxide].Mae * 1.05 + 0.02)
                reasons.Add($"MAE {oxide} ухудшилась больше допустимого порога.");
            if (candidateMetrics[oxide].Rmse > comparison[oxide].Rmse * 1.05 + 0.02)
                reasons.Add($"RMSE {oxide} ухудшилась больше допустимого порога.");
        }
        return new AcceptanceReport(reasons.Count == 0, prospective, reasons, candidateMetrics, oldMetrics, baseline,
            validation.Count, validation[0].DateBeg, validation[^1].DateBeg);
    }

    public static Dictionary<string, double> ErrorQuantiles(IReadOnlyList<PreparedRelease> rows,
        IReadOnlyList<SlagPredictionResult> predictions, double quantile) =>
        ForecastDataService.Oxides.ToDictionary(oxide => oxide, oxide =>
        {
            var sorted = rows.Select((row, i) => Math.Abs(predictions[i].Components[oxide].Prediction - row.Actual[oxide]!.Value))
                .Order().ToArray();
            var index = (sorted.Length - 1) * quantile;
            var lower = (int)Math.Floor(index);
            return sorted[lower] + (sorted[(int)Math.Ceiling(index)] - sorted[lower]) * (index - lower);
        });
}
