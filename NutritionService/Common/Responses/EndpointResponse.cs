using System.Text.Json.Serialization;

namespace NutritionService.Common.Responses;

public sealed class EndpointResponse<T>
{
    public int StatusCode { get; init; }

    public bool Success { get; init; }

    public string? Message { get; init; }

    public T? Data { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IDictionary<string, string[]>? Errors { get; init; }

    public static EndpointResponse<T> FromRequestResponse<TDto>(
        RequestResponse<TDto> response,
        Func<TDto, T> map,
        int successStatusCode = StatusCodes.Status200OK)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentNullException.ThrowIfNull(map);

        if (response.Success && response.Data is not null)
        {
            return new EndpointResponse<T>
            {
                StatusCode = successStatusCode,
                Success = true,
                Message = response.Message,
                Data = map(response.Data)
            };
        }

        return new EndpointResponse<T>
        {
            StatusCode = MapErrorTypeToStatusCode(response.ErrorType),
            Success = false,
            Message = response.Message
        };
    }

    public static EndpointResponse<T> Fail(
        int statusCode,
        string message,
        IDictionary<string, string[]>? errors = null) =>
        new()
        {
            StatusCode = statusCode,
            Success = false,
            Message = message,
            Errors = errors
        };

    private static int MapErrorTypeToStatusCode(ErrorType errorType) =>
        errorType switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
}
