using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NutritionService.Common.Responses;

namespace NutritionService.Common.ExceptionHandling;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var response = exception switch
        {
            ValidationException validationException => EndpointResponse<object>.Fail(
                StatusCodes.Status400BadRequest,
                "One or more validation errors occurred.",
                validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray())),

            BadHttpRequestException => EndpointResponse<object>.Fail(
                StatusCodes.Status400BadRequest,
                "The request body is malformed or contains invalid values."),

            UnauthorizedAccessException unauthorizedException => EndpointResponse<object>.Fail(
                StatusCodes.Status401Unauthorized,
                unauthorizedException.Message),

            DbUpdateException dbUpdateException
                when dbUpdateException.GetBaseException() is SqlException { Number: 2601 or 2627 } sqlException =>
                EndpointResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    sqlException.Message.Contains("IX_NutritionPreferences_UserId", StringComparison.OrdinalIgnoreCase)
                        ? "A nutrition preference already exists for the current user."
                        : "A resource with the same unique identifier already exists."),

            _ => LogAndCreateServerError(exception)
        };

        httpContext.Response.StatusCode = response.StatusCode;
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }

    private EndpointResponse<object> LogAndCreateServerError(Exception exception)
    {
        logger.LogError(exception, "Unhandled exception occurred while processing request.");

        return EndpointResponse<object>.Fail(
            StatusCodes.Status500InternalServerError,
            "An unexpected error occurred while processing your request.");
    }
}
