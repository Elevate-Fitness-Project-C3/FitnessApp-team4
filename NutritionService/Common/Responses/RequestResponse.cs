namespace NutritionService.Common.Responses;

public sealed class RequestResponse<T>
{
    public bool Success { get; init; }

    public string? Message { get; init; }

    public T? Data { get; init; }

    public ErrorType ErrorType { get; init; }

    public static RequestResponse<T> Ok(T data, string? message = null) =>
        new()
        {
            Success = true,
            Data = data,
            Message = message,
            ErrorType = ErrorType.None
        };

    public static RequestResponse<T> Fail(string message, ErrorType errorType = ErrorType.Validation) =>
        new()
        {
            Success = false,
            Message = message,
            ErrorType = errorType
        };
}
