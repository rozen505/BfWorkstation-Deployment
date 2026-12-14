using System.Net.Http.Json;
using System.Text.Json;

namespace Server.SlagPrediction;

public sealed class SlagPredictionApiClient(HttpClient httpClient,
    Microsoft.Extensions.Options.IOptions<SlagPredictionApiOptions> options)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public Task<SlagPredictionResponse> PredictAsync(
        SlagPredictionInput input,
        CancellationToken cancellationToken = default) =>
        PredictAsync([input], cancellationToken);

    public async Task<SlagPredictionResponse> PredictAsync(
        IReadOnlyList<SlagPredictionInput> inputs,
        CancellationToken cancellationToken = default,
        string? modelVersion = null)
    {
        using var bounded = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        bounded.CancelAfter(TimeSpan.FromSeconds(options.Value.TimeoutSeconds));
        cancellationToken = bounded.Token;
        using var response = await httpClient.PostAsJsonAsync(
            "api/v1/slag/predict",
            new SlagPredictionBatchRequest(inputs, modelVersion),
            JsonOptions,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var details = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new SlagPredictionApiException((int)response.StatusCode, details);
        }

        return await response.Content.ReadFromJsonAsync<SlagPredictionResponse>(
                   JsonOptions,
                   cancellationToken)
               ?? throw new SlagPredictionApiException(502, "Python API returned an empty response.");
    }

    public async Task<ModelInfo> GetModelAsync(string? version, CancellationToken token)
    {
        using var bounded = CancellationTokenSource.CreateLinkedTokenSource(token);
        bounded.CancelAfter(TimeSpan.FromSeconds(options.Value.TimeoutSeconds));
        token = bounded.Token;
        using var response = await httpClient.GetAsync(version is null ? "api/v1/slag/model" :
            "api/v1/slag/models/" + Uri.EscapeDataString(version), token);
        return await ReadAsync<ModelInfo>(response, token);
    }

    public async Task<ModelInfo> TrainAsync(ModelTrainRequest request, CancellationToken token)
    {
        using var response = await httpClient.PostAsJsonAsync("api/v1/slag/models/train", request, JsonOptions, token);
        return await ReadAsync<ModelInfo>(response, token);
    }

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response, CancellationToken token)
    {
        if (!response.IsSuccessStatusCode)
            throw new SlagPredictionApiException((int)response.StatusCode, await response.Content.ReadAsStringAsync(token));
        return await response.Content.ReadFromJsonAsync<T>(JsonOptions, token)
            ?? throw new SlagPredictionApiException(502, "Python API returned an empty response.");
    }
}

public sealed class SlagPredictionApiException(int statusCode, string details)
    : Exception($"Slag Predictions API returned HTTP {statusCode}: {details}")
{
    public int StatusCode { get; } = statusCode;

    public string Details { get; } = details;
}
