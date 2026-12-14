using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Server.SlagPrediction;

public sealed class ForecastStateStore : IDisposable
{
    private readonly object _gate = new();
    private readonly string _root;
    private readonly FileStream _lease;
    private readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    private readonly Dictionary<string, RebuildJob> _jobs = [];
    private readonly Dictionary<int, ModelSelection> _models;

    public ForecastStateStore(IConfiguration configuration, IWebHostEnvironment environment)
    {
        _root = Path.GetFullPath(configuration["SlagForecast:StateDirectory"] ??
            Path.Combine(environment.ContentRootPath, ".runtime", "slag-forecast"));
        Directory.CreateDirectory(_root);
        // A single durable queue owns this directory. OS releases the lease after a crash.
        _lease = new FileStream(Path.Combine(_root, "owner.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        Directory.CreateDirectory(Path.Combine(_root, "jobs"));
        Directory.CreateDirectory(Path.Combine(_root, "forecasts"));
        _models = Read<Dictionary<int, ModelSelection>>(Path.Combine(_root, "models.json")) ?? [];
        foreach (var (furnaceId, selection) in _models.ToArray())
            if (selection.Version == "slag-residual-ridge-v3-expanded")
                _models[furnaceId] = selection with { Info = selection.Info with { InputSchema = "legacy_export_material_rows_v1" } };
        foreach (var directory in Directory.EnumerateDirectories(Path.Combine(_root, "jobs")))
        {
            var job = Read<RebuildJob>(Path.Combine(directory, "status.json"));
            if (job is null) continue;
            _jobs[job.Id] = job;
            if (job.Status is "queued" or "running")
            {
                job.Status = "interrupted";
                job.Error = "Сервер был остановлен. Запустите перестройку повторно.";
                job.FinishedAtUtc = DateTimeOffset.UtcNow;
                AppendEvent(job, "interrupted", job.Progress, job.Error);
            }
        }
    }

    public string JobDirectory(string id)
    {
        if (!Guid.TryParseExact(id, "N", out _)) throw new ArgumentException("Invalid job ID.");
        return Path.Combine(_root, "jobs", id);
    }

    public RebuildJob CreateJob(RebuildRequest request)
    {
        lock (_gate)
        {
            if (_jobs.Values.Any(x => x.Status is "queued" or "running"))
                throw new RebuildAlreadyRunningException();
            var job = new RebuildJob { Id = Guid.NewGuid().ToString("N"), Request = request };
            Directory.CreateDirectory(JobDirectory(job.Id));
            _jobs.Add(job.Id, job);
            AppendEvent(job, "queued", 0, "Перестройка поставлена в очередь.");
            return Clone(job);
        }
    }

    public RebuildJob? GetJob(string id) { lock (_gate) return _jobs.TryGetValue(id, out var value) ? Clone(value) : null; }
    public IReadOnlyList<RebuildJob> GetJobs() { lock (_gate) return _jobs.Values.OrderByDescending(x => x.CreatedAtUtc).Take(20).Select(Clone).ToList(); }
    public void UpdateJob(string id, string stage, int progress, string message, Action<RebuildJob>? update = null)
    {
        lock (_gate)
        {
            var job = _jobs[id];
            update?.Invoke(job);
            AppendEvent(job, stage, progress, message);
        }
    }

    public void SaveJobArtifact<T>(string id, string name, T value)
    {
        if (name != Path.GetFileName(name)) throw new ArgumentException("Invalid artifact name.");
        AtomicWrite(Path.Combine(JobDirectory(id), name), value);
    }

    public ModelSelection? GetModel(int furnaceId) { lock (_gate) return _models.GetValueOrDefault(furnaceId); }
    public IReadOnlyList<ModelSelection> GetModels() { lock (_gate) return _models.Values.OrderBy(x => x.FurnaceId).ToList(); }
    public void SetModel(int furnaceId, ModelInfo model, string? expectedVersion = null,
        bool compareCurrent = false, bool requireIdle = false)
    {
        lock (_gate)
        {
            var previous = _models.GetValueOrDefault(furnaceId);
            if (model.FurnaceId != furnaceId) throw new ArgumentException("Модель относится к другой печи.");
            if (requireIdle && _jobs.Values.Any(x => x.Status is "queued" or "running"))
                throw new RebuildAlreadyRunningException();
            if (compareCurrent && previous?.Version != expectedVersion)
                throw new ModelSelectionChangedException();
            var replacement = new ModelSelection(furnaceId, model.Version, previous?.Version, DateTimeOffset.UtcNow, model);
            var snapshot = new Dictionary<int, ModelSelection>(_models) { [furnaceId] = replacement };
            // Commit the pointer before publishing it to concurrent requests.
            AtomicWrite(Path.Combine(_root, "models.json"), snapshot);
            _models[furnaceId] = replacement;
        }
    }

    public CachedForecast? ReadForecast(int furnaceId, DateTime date, string version, SlagPredictionInput input) =>
        Read<CachedForecast>(ForecastPath(furnaceId, date, version, input));
    public void SaveForecast(int furnaceId, SlagPredictionResult result, SlagPredictionInput input) =>
        AtomicWrite(ForecastPath(furnaceId, result.DateBeg, result.ModelVersion, input), new CachedForecast(result, DateTimeOffset.UtcNow));

    private string ForecastPath(int furnaceId, DateTime date, string version, SlagPredictionInput input)
    {
        var key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            $"{furnaceId}:{date.Ticks}:{version}:{JsonSerializer.Serialize(input, _json)}")));
        return Path.Combine(_root, "forecasts", key + ".json");
    }
    private void AppendEvent(RebuildJob job, string stage, int progress, string message)
    {
        job.Stage = stage; job.Progress = Math.Clamp(progress, 0, 100);
        job.Events.Add(new RebuildEvent(job.Events.Count + 1, DateTimeOffset.UtcNow, stage, job.Progress, message));
        AtomicWrite(Path.Combine(JobDirectory(job.Id), "status.json"), job);
    }
    private T? Read<T>(string path) => File.Exists(path) ? JsonSerializer.Deserialize<T>(File.ReadAllText(path), _json) : default;
    private RebuildJob Clone(RebuildJob job) => JsonSerializer.Deserialize<RebuildJob>(JsonSerializer.Serialize(job, _json), _json)!;
    private void AtomicWrite<T>(string path, T value)
    {
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(value, _json), Encoding.UTF8);
        File.Move(temporary, path, overwrite: true);
    }
    public void Dispose() => _lease.Dispose();
}

public sealed class RebuildAlreadyRunningException() : Exception("Уже выполняется перестройка модели.");
public sealed class ModelSelectionChangedException() : Exception("Действующая версия изменилась. Повторите проверку.");
