using Microsoft.AspNetCore.Mvc;
using Server.SlagPrediction;

namespace Server.Controllers;

[Route("api/slag-predictions")]
[ApiController]
public sealed class SlagPredictionsController(
    SlagPredictionInputFactory inputFactory,
    SlagPredictionApiClient apiClient, ForecastModelService models) : ControllerBase
{
    [HttpPost("predict-release")]
    public async Task<ActionResult<SlagPredictionResponse>> PredictRelease(
        SlagPredictionForReleaseRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var model = await models.CurrentAsync(request.FurnaceId, cancellationToken);
            if (model is null) return NotFound(new { message = "Для этой печи модель ещё не выбрана." });
            var input = await inputFactory.BuildAsync(
                request.FurnaceId,
                request.DateBeg,
                cancellationToken, model.Info.InputSchema);
            return Ok(await apiClient.PredictAsync([input], cancellationToken, model.Version));
        }
        catch (SlagPredictionInputException exception)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Slag prediction input is unavailable",
                Detail = exception.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (SlagPredictionApiException exception)
        {
            return MapApiError(exception);
        }
    }

    [HttpPost("predict-prepared")]
    public async Task<ActionResult<SlagPredictionResponse>> PredictPrepared(
        SlagPredictionBatchRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await apiClient.PredictAsync(request.Records, cancellationToken, request.ModelVersion));
        }
        catch (SlagPredictionApiException exception)
        {
            return MapApiError(exception);
        }
    }

    [HttpGet("input")]
    public async Task<ActionResult<SlagPredictionInput>> GetPreparedInput(
        int furnaceId,
        DateTime dateBeg,
        CancellationToken cancellationToken)
    {
        try
        {
            var model = await models.CurrentAsync(furnaceId, cancellationToken);
            return Ok(await inputFactory.BuildAsync(furnaceId, dateBeg, cancellationToken, model?.Info.InputSchema ?? "turnover_totals_v1"));
        }
        catch (SlagPredictionInputException exception)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Slag prediction input is unavailable",
                Detail = exception.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
    }

    private ObjectResult MapApiError(SlagPredictionApiException exception)
    {
        var isValidationError = exception.StatusCode is 400 or 422;
        var statusCode = isValidationError
            ? StatusCodes.Status422UnprocessableEntity
            : StatusCodes.Status502BadGateway;
        return StatusCode(statusCode, new ProblemDetails
        {
            Title = isValidationError
                ? "Slag prediction input was rejected"
                : "Slag Predictions API is unavailable",
            Detail = exception.Details,
            Status = statusCode
        });
    }
}
