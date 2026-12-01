using FitnessProfileService.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Extensions.ExceptionHandling
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {

            if (exception is BadHttpRequestException)
            {

                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid request.",
                    Detail = "The request body is malformed or contains invalid values.",
                    Instance = httpContext.Request.Path
                };

                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

                await httpContext.Response.WriteAsJsonAsync(
                    problemDetails,
                    cancellationToken);

                return true;
            }

            if (exception is ConflictException conflictException)
            {
                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "The request conflicts with the current resource state.",
                    Detail = conflictException.Message,
                    Instance = httpContext.Request.Path
                };

                httpContext.Response.StatusCode = StatusCodes.Status409Conflict;

                await httpContext.Response.WriteAsJsonAsync(
                    problemDetails,
                    cancellationToken);

                return true;
            }

            if (exception is NotFoundException notFoundException)
            {
                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Resource not found.",
                    Detail = notFoundException.Message,
                    Instance = httpContext.Request.Path
                };

                httpContext.Response.StatusCode = StatusCodes.Status404NotFound;

                await httpContext.Response.WriteAsJsonAsync(
                    problemDetails,
                    cancellationToken);

                return true;
            }

            if (exception is DbUpdateException &&
                exception.GetBaseException() is SqlException { Number: 2601 or 2627 } sqlException)
            {

                var detail = sqlException.Message.Contains(
                    "IX_FitnessProfiles_UserId",
                    StringComparison.OrdinalIgnoreCase)
                    ? "A fitness profile already exists for the current user."
                    : "A resource with the same unique identifier already exists.";

                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "The request conflicts with the current resource state.",
                    Detail = detail,
                    Instance = httpContext.Request.Path
                };

                httpContext.Response.StatusCode = StatusCodes.Status409Conflict;

                await httpContext.Response.WriteAsJsonAsync(
                    problemDetails,
                    cancellationToken);

                return true;
            }

            if (exception is ValidationException validationException)
            {
                var errors = validationException.Errors
                    .GroupBy(errors => errors.PropertyName)
                    .ToDictionary(
                     group => group.Key,
                     group => group.Select(errors => errors.ErrorMessage).ToArray());


                var problemDetails = new ValidationProblemDetails(errors)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "One or more validation errors occurred.",
                    Instance = httpContext.Request.Path
                };

                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

                await httpContext.Response.WriteAsJsonAsync(
                    problemDetails,
                    cancellationToken);

                return true;
            }

            return false;
        }
    }
}
