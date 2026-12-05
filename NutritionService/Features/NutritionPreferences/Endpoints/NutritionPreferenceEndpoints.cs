using MediatR;
using Microsoft.AspNetCore.Mvc;
using NutritionService.Common.Responses;
using NutritionService.Features.NutritionPreferences.Commands;
using NutritionService.Features.NutritionPreferences.Queries;
using NutritionService.Features.NutritionPreferences.ViewModels;

namespace NutritionService.Features.NutritionPreferences.Endpoints;

public static class NutritionPreferenceEndpoints
{
    public static IEndpointRouteBuilder MapNutritionPreferenceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/nutrition/preference")
            .RequireAuthorization()
            .WithTags("Nutrition Preferences");

        group.MapGet("", async (
            [FromServices] IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetMyNutritionPreferenceQuery(), cancellationToken);

            var response = EndpointResponse<GetMyNutritionPreferenceViewModel>.FromRequestResponse(
                result,
                dto => new GetMyNutritionPreferenceViewModel(
                    dto.HasPreference,
                    dto.Goal,
                    dto.UpdatedAtUtc,
                    dto.Prompt));

            return Results.Json(response, statusCode: response.StatusCode);
        })
        .WithName("GetMyNutritionPreference")
        .Produces<EndpointResponse<GetMyNutritionPreferenceViewModel>>(StatusCodes.Status200OK)
        .Produces<EndpointResponse<object>>(StatusCodes.Status401Unauthorized);

        group.MapPut("", async (
            [FromBody] SetNutritionGoalRequestViewModel request,
            [FromServices] IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new SetNutritionGoalCommand(request.Goal), cancellationToken);

            var response = EndpointResponse<SetNutritionGoalViewModel>.FromRequestResponse(
                result,
                dto => new SetNutritionGoalViewModel(
                    dto.Goal,
                    dto.UpdatedAtUtc,
                    dto.IsCreated));

            return Results.Json(response, statusCode: response.StatusCode);
        })
        .WithName("SetNutritionGoal")
        .Produces<EndpointResponse<SetNutritionGoalViewModel>>(StatusCodes.Status200OK)
        .Produces<EndpointResponse<object>>(StatusCodes.Status400BadRequest)
        .Produces<EndpointResponse<object>>(StatusCodes.Status401Unauthorized)
        .Produces<EndpointResponse<object>>(StatusCodes.Status409Conflict);

        return group;
    }
}
