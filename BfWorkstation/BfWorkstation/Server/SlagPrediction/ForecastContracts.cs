using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Server.SlagPrediction;

public sealed class ForecastHistoryQuery
{
    [Range(1, 100)] public int FurnaceId { get; set; } = 1;
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    [Range(0, 1000000)] public int Offset { get; set; }
    [Range(1, 100)] public int Count { get; set; } = 25;
}

public sealed record FurnaceDataInfo(int FurnaceId, string Name, int Releases, int Analyses,
    int PreparedReleases, DateTime? From, DateTime? To);
public sealed record ForecastSourceInfo(IReadOnlyList<FurnaceDataInfo> Furnaces, string InputAnchor,
    string HistoryAvailability, DateTimeOffset CheckedAtUtc);
public sealed record ForecastRelease(int FurnaceId, int OutputNumber, DateTime DateBeg, DateTime DateEnd,
    bool InputsReady, IReadOnlyList<int> MissingTurnovers, IReadOnlyDictionary<string, double?> Actual,
    SlagPredictionResult? Prediction, DateTimeOffset? ComputedAtUtc, string PredictionKind);
public sealed record ForecastHistoryResponse(IReadOnlyList<ForecastRelease> Releases, int TotalCount,
    int Offset, int Count, string? ModelVersion, string? PredictionError, DateTimeOffset UpdatedAtUtc);
public sealed record PreparedRelease(int FurnaceId, int OutputNumber, DateTime DateBeg, DateTime DateEnd,
    SlagPredictionInput Input, IReadOnlyDictionary<string, double?> Actual, IReadOnlyList<int> MissingTurnovers,
    SlagPredictionInput? LegacyInput = null)
{
    public bool InputsReady => MissingTurnovers.Count == 0;
    public bool HasTargets => Actual.Values.All(x => x.HasValue && double.IsFinite(x.Value) && x > 0 && x < 100);
    public SlagPredictionInput ForModel(ModelInfo info) => info.InputSchema switch
    {
        "turnover_totals_v1" => Input,
        "legacy_export_material_rows_v1" => LegacyInput ?? throw new InvalidOperationException("Legacy model input is unavailable."),
        _ => throw new InvalidOperationException("Неизвестная схема входов модели.")
    };
}
public sealed record CachedForecast(SlagPredictionResult Prediction, DateTimeOffset ComputedAtUtc);

public sealed class RebuildRequest
{
    [Range(1, 100)] public int FurnaceId { get; set; } = 1;
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    [Range(100, 10000)] public int MaxReleases { get; set; } = 2000;
    public bool ActivateIfAccepted { get; set; } = true;
    public bool RecalculateInputs { get; set; }
}

public sealed record ModelInfo(
    [property: JsonPropertyName("version")] string Version,
    [property: JsonPropertyName("operating_mode")] string OperatingMode,
    [property: JsonPropertyName("feature_count")] int FeatureCount,
    [property: JsonPropertyName("feature_set")] string FeatureSet,
    [property: JsonPropertyName("furnace_id")] int FurnaceId,
    [property: JsonPropertyName("training_rows")] int? TrainingRows,
    [property: JsonPropertyName("training_start")] string? TrainingStart,
    [property: JsonPropertyName("training_end")] string? TrainingEnd,
    [property: JsonPropertyName("input_schema")] string InputSchema = "turnover_totals_v1");
public sealed record ModelSelection(int FurnaceId, string Version, string? PreviousVersion,
    DateTimeOffset ActivatedAtUtc, ModelInfo Info);
public sealed record TrainingRecord(
    [property: JsonPropertyName("input")] SlagPredictionInput Input,
    [property: JsonPropertyName("actual")] IReadOnlyDictionary<string, double?> Actual);
public sealed record ModelTrainRequest(
    [property: JsonPropertyName("version")] string Version,
    [property: JsonPropertyName("furnace_id")] int FurnaceId,
    [property: JsonPropertyName("feature_set")] string FeatureSet,
    [property: JsonPropertyName("records")] IReadOnlyList<TrainingRecord> Records,
    [property: JsonPropertyName("error_q80")] IReadOnlyDictionary<string, double>? ErrorQ80 = null,
    [property: JsonPropertyName("error_q90")] IReadOnlyDictionary<string, double>? ErrorQ90 = null,
    [property: JsonPropertyName("metadata")] IReadOnlyDictionary<string, string>? Metadata = null);
public sealed record ComponentMetrics(double Mae, double Rmse, int Count);
public sealed record AcceptanceReport(bool Accepted, bool Prospective, IReadOnlyList<string> Reasons,
    IReadOnlyDictionary<string, ComponentMetrics> Candidate,
    IReadOnlyDictionary<string, ComponentMetrics>? Incumbent,
    IReadOnlyDictionary<string, ComponentMetrics> Baseline, int ValidationRows, DateTime ValidationFrom,
    DateTime ValidationTo);
public sealed record RebuildEvent(long Id, DateTimeOffset AtUtc, string Stage, int Progress, string Message);
public sealed class RebuildJob
{
    public string Id { get; set; } = "";
    public RebuildRequest Request { get; set; } = new();
    public string Status { get; set; } = "queued";
    public string Stage { get; set; } = "queued";
    public int Progress { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? FinishedAtUtc { get; set; }
    public string? CandidateVersion { get; set; }
    public string? Error { get; set; }
    public bool Activated { get; set; }
    public AcceptanceReport? Report { get; set; }
    public List<RebuildEvent> Events { get; set; } = [];
}
