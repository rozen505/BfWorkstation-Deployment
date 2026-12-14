using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.Features;
using Server.SlagPrediction;

namespace Server.Controllers;

[ApiController]
[Route("api/slag-forecast")]
public sealed class SlagForecastController(ForecastDataService data, ForecastHistoryService history,
    ForecastModelService models, ForecastStateStore store, ModelRebuildCoordinator rebuild,
    SlagPredictionApiClient api) : ControllerBase
{
    [HttpGet("source")]
    public async Task<ActionResult<ForecastSourceInfo>> Source(CancellationToken token) => Ok(await data.GetSourceAsync(token));

    [HttpGet("history")]
    public async Task<ActionResult<ForecastHistoryResponse>> History([FromQuery] ForecastHistoryQuery query, CancellationToken token)
    {
        try { return Ok(await history.GetAsync(query, token)); }
        catch (ArgumentException ex) { return BadRequest(new ProblemDetails { Title = ex.Message, Status = 400 }); }
    }

    [HttpGet("models/{furnaceId:int}")]
    public async Task<ActionResult<ModelSelection>> Model(int furnaceId, CancellationToken token)
    {
        try { return (await models.CurrentAsync(furnaceId, token)) is { } model ? Ok(model) : NotFound(); }
        catch (Exception ex) when (ex is HttpRequestException or SlagPredictionApiException or TaskCanceledException)
        { return StatusCode(503, new ProblemDetails { Title = "Сервис модели недоступен.", Status = 503 }); }
    }

    [HttpPost("models/{furnaceId:int}/rollback")]
    public async Task<ActionResult<ModelSelection>> Rollback(int furnaceId, CancellationToken token)
    {
        if (store.GetJobs().Any(x => x.Status is "queued" or "running")) return Conflict(new { message = "Дождитесь завершения перестройки." });
        var selected = store.GetModel(furnaceId);
        if (selected?.PreviousVersion is null) return Conflict(new { message = "Предыдущая версия отсутствует." });
        var previous = await api.GetModelAsync(selected.PreviousVersion, token);
        if (previous.FurnaceId != furnaceId) return Conflict(new { message = "Версия относится к другой печи." });
        try { store.SetModel(furnaceId, previous, selected.Version, compareCurrent: true, requireIdle: true); }
        catch (Exception ex) when (ex is ModelSelectionChangedException or RebuildAlreadyRunningException)
        { return Conflict(new { message = ex.Message }); }
        return Ok(store.GetModel(furnaceId));
    }

    [HttpGet("rebuilds")]
    public ActionResult<IReadOnlyList<RebuildJob>> Jobs() => Ok(store.GetJobs());

    [HttpPost("rebuilds")]
    public ActionResult<RebuildJob> Start(RebuildRequest request)
    {
        try { var job = rebuild.Enqueue(request); return AcceptedAtAction(nameof(Job), new { id = job.Id }, job); }
        catch (RebuildAlreadyRunningException ex) { return Conflict(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new ProblemDetails { Title = ex.Message, Status = 400 }); }
    }

    [HttpGet("rebuilds/{id}")]
    public ActionResult<RebuildJob> Job(string id) => store.GetJob(id) is { } job ? Ok(job) : NotFound();

    [HttpGet("rebuilds/{id}/events")]
    public async Task Events(string id, [FromQuery] long after = 0, CancellationToken token = default)
    {
        if (store.GetJob(id) is null) { Response.StatusCode = 404; return; }
        if (long.TryParse(Request.Headers["Last-Event-ID"], out var last)) after = Math.Max(after, last);
        Response.ContentType = "text/event-stream";
        Response.Headers.CacheControl = "no-cache";
        Response.Headers["X-Accel-Buffering"] = "no";
        HttpContext.Features.Get<IHttpResponseBodyFeature>()?.DisableBuffering();
        var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        await Response.WriteAsync("retry: 3000\n\n", token);
        var heartbeat = DateTimeOffset.UtcNow;
        while (!token.IsCancellationRequested)
        {
            var job = store.GetJob(id)!;
            foreach (var item in job.Events.Where(x => x.Id > after))
            {
                await Response.WriteAsync($"id: {item.Id}\nevent: progress\ndata: {JsonSerializer.Serialize(item, json)}\n\n", token);
                after = item.Id;
            }
            if (job.Status is not ("queued" or "running"))
            {
                await Response.WriteAsync($"event: done\ndata: {JsonSerializer.Serialize(job, json)}\n\n", token);
                await Response.Body.FlushAsync(token);
                return;
            }
            if (DateTimeOffset.UtcNow - heartbeat > TimeSpan.FromSeconds(10))
            { await Response.WriteAsync(": heartbeat\n\n", token); heartbeat = DateTimeOffset.UtcNow; }
            await Response.Body.FlushAsync(token);
            await Task.Delay(500, token);
        }
    }
}
