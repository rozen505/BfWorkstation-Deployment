namespace PredictionCalculator;

public sealed class PredictionCalculationOptions
{
    public const string SectionName = "PredictionCalculation";

    public int[] FurnaceNumbers { get; init; } = [2];

    public int ReleasesCount { get; init; } = 100000;
}
