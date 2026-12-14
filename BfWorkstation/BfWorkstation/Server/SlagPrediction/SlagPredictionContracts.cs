using System.Text.Json.Serialization;

namespace Server.SlagPrediction;

public sealed record SlagPredictionForReleaseRequest(int FurnaceId, DateTime DateBeg);

public sealed record SlagPredictionBatchRequest(
    [property: JsonPropertyName("records")] IReadOnlyList<SlagPredictionInput> Records,
    [property: JsonPropertyName("model_version")] string? ModelVersion = null);

public sealed class SlagPredictionInput
{
    [JsonPropertyName("DateBeg")]
    public DateTime DateBeg { get; set; }

    [JsonPropertyName("interval_1")]
    public double? Interval1 { get; set; }

    [JsonPropertyName("interval_2")]
    public double? Interval2 { get; set; }

    [JsonPropertyName("interval_3")]
    public double? Interval3 { get; set; }

    [JsonPropertyName("exist_1")]
    public int Exist1 { get; set; }

    [JsonPropertyName("exist_2")]
    public int Exist2 { get; set; }

    [JsonPropertyName("exist_3")]
    public int Exist3 { get; set; }

    [JsonPropertyName("lab_CaO_2")]
    public double? LabCaO2 { get; set; }

    [JsonPropertyName("lab_SiO2_2")]
    public double? LabSiO22 { get; set; }

    [JsonPropertyName("lab_Al2O3_2")]
    public double? LabAl2O32 { get; set; }

    [JsonPropertyName("lab_MgO_2")]
    public double? LabMgO2 { get; set; }

    [JsonPropertyName("lab_CaO_3")]
    public double? LabCaO3 { get; set; }

    [JsonPropertyName("lab_SiO2_3")]
    public double? LabSiO23 { get; set; }

    [JsonPropertyName("lab_Al2O3_3")]
    public double? LabAl2O33 { get; set; }

    [JsonPropertyName("lab_MgO_3")]
    public double? LabMgO3 { get; set; }

    [JsonPropertyName("lab_CaO_4")]
    public double? LabCaO4 { get; set; }

    [JsonPropertyName("lab_SiO2_4")]
    public double? LabSiO24 { get; set; }

    [JsonPropertyName("lab_Al2O3_4")]
    public double? LabAl2O34 { get; set; }

    [JsonPropertyName("lab_MgO_4")]
    public double? LabMgO4 { get; set; }

    [JsonPropertyName("CaO_1")]
    public double? CaO1 { get; set; }

    [JsonPropertyName("SiO2_1")]
    public double? SiO21 { get; set; }

    [JsonPropertyName("Al2O3_1")]
    public double? Al2O31 { get; set; }

    [JsonPropertyName("MgO_1")]
    public double? MgO1 { get; set; }

    [JsonPropertyName("CaO_2")]
    public double? CaO2 { get; set; }

    [JsonPropertyName("SiO2_2")]
    public double? SiO22 { get; set; }

    [JsonPropertyName("Al2O3_2")]
    public double? Al2O32 { get; set; }

    [JsonPropertyName("MgO_2")]
    public double? MgO2 { get; set; }

    [JsonPropertyName("CaO_3")]
    public double? CaO3 { get; set; }

    [JsonPropertyName("SiO2_3")]
    public double? SiO23 { get; set; }

    [JsonPropertyName("Al2O3_3")]
    public double? Al2O33 { get; set; }

    [JsonPropertyName("MgO_3")]
    public double? MgO3 { get; set; }

    [JsonPropertyName("CaO_4")]
    public double? CaO4 { get; set; }

    [JsonPropertyName("SiO2_4")]
    public double? SiO24 { get; set; }

    [JsonPropertyName("Al2O3_4")]
    public double? Al2O34 { get; set; }

    [JsonPropertyName("MgO_4")]
    public double? MgO4 { get; set; }

    [JsonPropertyName("CaO_5")]
    public double? CaO5 { get; set; }

    [JsonPropertyName("SiO2_5")]
    public double? SiO25 { get; set; }

    [JsonPropertyName("Al2O3_5")]
    public double? Al2O35 { get; set; }

    [JsonPropertyName("MgO_5")]
    public double? MgO5 { get; set; }

    [JsonPropertyName("CaO_6")]
    public double? CaO6 { get; set; }

    [JsonPropertyName("SiO2_6")]
    public double? SiO26 { get; set; }

    [JsonPropertyName("Al2O3_6")]
    public double? Al2O36 { get; set; }

    [JsonPropertyName("MgO_6")]
    public double? MgO6 { get; set; }

    [JsonPropertyName("CaO_7")]
    public double? CaO7 { get; set; }

    [JsonPropertyName("SiO2_7")]
    public double? SiO27 { get; set; }

    [JsonPropertyName("Al2O3_7")]
    public double? Al2O37 { get; set; }

    [JsonPropertyName("MgO_7")]
    public double? MgO7 { get; set; }
}

public sealed record SlagPredictionResponse(
    [property: JsonPropertyName("records")] IReadOnlyList<SlagPredictionResult> Records);

public sealed record SlagPredictionResult(
    [property: JsonPropertyName("date_beg")] DateTime DateBeg,
    [property: JsonPropertyName("model_version")] string ModelVersion,
    [property: JsonPropertyName("prediction_status")] string PredictionStatus,
    [property: JsonPropertyName("caution_reasons")] IReadOnlyList<string> CautionReasons,
    [property: JsonPropertyName("diagnostics")] PredictionDiagnostics Diagnostics,
    [property: JsonPropertyName("components")] IReadOnlyDictionary<string, ComponentPrediction> Components);

public sealed record PredictionDiagnostics(
    [property: JsonPropertyName("missing_feature_share")] double MissingFeatureShare,
    [property: JsonPropertyName("out_of_range_feature_share")] double OutOfRangeFeatureShare,
    [property: JsonPropertyName("burden_change_score")] double? BurdenChangeScore,
    [property: JsonPropertyName("uncertainty_factor")] double UncertaintyFactor,
    [property: JsonPropertyName("missing_model_columns")] IReadOnlyList<string> MissingModelColumns);

public sealed record ComponentPrediction(
    [property: JsonPropertyName("baseline")] double Baseline,
    [property: JsonPropertyName("prediction")] double Prediction,
    [property: JsonPropertyName("correction")] double Correction,
    [property: JsonPropertyName("lower80")] double Lower80,
    [property: JsonPropertyName("upper80")] double Upper80,
    [property: JsonPropertyName("lower90")] double Lower90,
    [property: JsonPropertyName("upper90")] double Upper90,
    [property: JsonPropertyName("error90")] double Error90);
