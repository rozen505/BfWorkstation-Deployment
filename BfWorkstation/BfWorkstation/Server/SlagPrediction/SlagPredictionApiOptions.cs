namespace Server.SlagPrediction;

public sealed class SlagPredictionApiOptions
{
    public const string SectionName = "SlagPredictionApi";

    public string BaseUrl { get; set; } = "http://localhost:8000";

    public int TimeoutSeconds { get; set; } = 15;

    public int TrainingTimeoutSeconds { get; set; } = 600;
}
