using MediatR;
using Microsoft.AspNetCore.Mvc;
using NutritionService.Common.Responses;
using NutritionService.Features.CalorieTargets.Orchestrators;
using NutritionService.Features.CalorieTargets.ViewModels;

namespace NutritionService.Features.CalorieTargets.Endpoints;

public static class CalorieTargetEndpoints
{
    public static IEndpointRouteBuilder MapCalorieTargetEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/nutrition/calorie-target")
            .RequireAuthorization()
            .WithTags("Calorie Targets");

        group.MapGet("", async (
            [FromServices] IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetDailyCalorieTargetRequest(), cancellationToken);

            var response = EndpointResponse<GetDailyCalorieTargetViewModel>.FromRequestResponse(
                result,
                dto => new GetDailyCalorieTargetViewModel(
                    dto.Status,
                    dto.UnavailableReason,
                    dto.Goal,
                    dto.BaselineTdeeKcal,
                    dto.EstimatedDailyCaloriesKcal,
                    dto.AdjustmentKcal,
                    dto.Unit,
                    dto.IsGeneralEstimate,
                    dto.Disclaimer,
                    dto.ActionGuidance,
                    dto.TdeeCalculatedAtUtc));

            return Results.Json(response, statusCode: response.StatusCode);
        })
        .WithName("GetDailyCalorieTarget")
        .Produces<EndpointResponse<GetDailyCalorieTargetViewModel>>(StatusCodes.Status200OK)
        .Produces<EndpointResponse<object>>(StatusCodes.Status401Unauthorized);

        return group;
    }
}
