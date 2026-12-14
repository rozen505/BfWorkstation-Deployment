using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Server.SlagPrediction;

var checks = 0;
void Check(bool value, string message) { if (!value) throw new Exception(message); checks++; }
var start = new DateTime(2026, 7, 1);
var rows = Enumerable.Range(0, 40).Select(i => new PreparedRelease(1, i, start.AddHours(i), start.AddHours(i + 1),
    new SlagPredictionInput { DateBeg = start.AddHours(i) },
    ForecastDataService.Oxides.ToDictionary(x => x, _ => (double?)20), [])).ToArray();
SlagPredictionResult[] Predictions(double error, double baselineError = 2) => rows.Select(row =>
    new SlagPredictionResult(row.DateBeg, "test", "normal", [], new PredictionDiagnostics(0, 0, 0, 1, []),
        ForecastDataService.Oxides.ToDictionary(x => x, _ => new ComponentPrediction(
            20 + baselineError, 20 + error, error - baselineError, 19, 21, 18, 22, 2)))).ToArray();
var info = new ModelInfo("old", "shadow", 90, "v1_plus_central", 1, 100, "2026-01-01", "2026-06-01");
var accepted = ModelAcceptance.Evaluate(rows, Predictions(.5), Predictions(1), info);
Check(accepted.Accepted && accepted.Prospective, "A better future candidate should pass.");
Check(!ModelAcceptance.Evaluate(rows, Predictions(.5), Predictions(1), info with { TrainingEnd = "2026-07-21" }).Accepted,
    "An overlapping period must not activate.");
Check(!ModelAcceptance.Evaluate(rows, Predictions(.5), Predictions(1), info with { TrainingEnd = null }).Prospective,
    "Unknown incumbent training end must not count as future evidence.");
Check(!ModelAcceptance.Evaluate(rows, Predictions(1.5), Predictions(1), info).Accepted, "A worse candidate must fail.");
Check(ModelAcceptance.Evaluate(rows, Predictions(.5), null, null).Accepted, "First model should beat its baseline.");
var perOxideRegression = Predictions(.5);
foreach (var item in perOxideRegression) ((Dictionary<string, ComponentPrediction>)item.Components)["MgO"] = new ComponentPrediction(22, 22, 0, 21, 23, 20, 24, 2);
Check(!ModelAcceptance.Evaluate(rows, perOxideRegression, Predictions(1), info).Accepted, "Single oxide degradation must fail.");
var burdenRows = Enumerable.Range(1, 7).SelectMany(turnover => new[] { "Coke", "Others", "Pellets", "Sinter" }
    .Select((material, index) => new CommonServices.NpgDbEntities.SiPrediction
        { Oborot = turnover, MaterialType = material, CaOMass = turnover * 100 + index })).Reverse().ToArray();
var totalInput = new SlagPredictionInput(); var legacyInput = new SlagPredictionInput();
SlagPredictionInputFactory.ReplaceBurden(totalInput, burdenRows);
SlagPredictionInputFactory.ReplaceBurden(legacyInput, burdenRows, "legacy_export_material_rows_v1");
Check(totalInput.CaO1 == 406 && totalInput.CaO7 == 2806, "New inputs must sum materials by turnover.");
Check(legacyInput.CaO1 == 100 && legacyInput.CaO2 == 101 && legacyInput.CaO7 == 202,
    "Legacy inputs must reproduce the original export ordering.");

var root = Path.Combine(Path.GetTempPath(), "nir-forecast-check-" + Guid.NewGuid().ToString("N"));
var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
    { ["SlagForecast:StateDirectory"] = root }).Build();
var environment = new CheckEnvironment { ContentRootPath = root };
string jobId;
using (var store = new ForecastStateStore(configuration, environment))
{
    store.SetModel(1, info);
    store.SetModel(1, info with { Version = "new" });
    Check(store.GetModel(1)!.PreviousVersion == "old", "Model previous version must be retained.");
    try { store.SetModel(1, info, "old", compareCurrent: true); Check(false, "Stale acceptance replaced a newer model."); }
    catch (ModelSelectionChangedException) { checks++; }
    var job = store.CreateJob(new RebuildRequest());
    jobId = job.Id;
    try { store.CreateJob(new RebuildRequest()); Check(false, "Duplicate active job accepted."); }
    catch (RebuildAlreadyRunningException) { checks++; }
    store.UpdateJob(job.Id, "training", 35, "training", x => x.Status = "running");
    Check(store.GetJob(job.Id)!.Events.Select(x => x.Id).SequenceEqual(new long[] { 1, 2 }), "Events must be ordered.");
    var prediction = Predictions(.5)[0];
    store.SaveForecast(1, prediction, rows[0].Input);
    Check(store.ReadForecast(1, rows[0].DateBeg, "test", rows[0].Input) is not null, "Forecast should persist.");
    rows[0].Input.CaO1 = 999;
    Check(store.ReadForecast(1, rows[0].DateBeg, "test", rows[0].Input) is null, "Changed inputs must invalidate cache.");
    try { using var duplicate = new ForecastStateStore(configuration, environment); Check(false, "Duplicate queue owner accepted."); }
    catch (IOException) { checks++; }
}
using (var store = new ForecastStateStore(configuration, environment))
{
    Check(store.GetModel(1)!.Version == "new", "Selected model must survive restart.");
    var job = store.GetJob(jobId)!;
    Check(job.Status == "interrupted" && job.Events.Count == 3, "Restart must expose interrupted job.");
    Check(store.GetModel(2) is null, "Models must stay separated by furnace.");
}
Console.WriteLine($"Forecast checks passed: {checks}. Temporary evidence: {root}");

sealed class CheckEnvironment : IWebHostEnvironment
{
    public string ApplicationName { get; set; } = "ForecastChecks";
    public string EnvironmentName { get; set; } = "Development";
    public string WebRootPath { get; set; } = "";
    public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    public string ContentRootPath { get; set; } = "";
    public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
}
