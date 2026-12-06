using MediatR;
using Microsoft.AspNetCore.Mvc;
using NutritionService.Common.Responses;
using NutritionService.Enums;
using NutritionService.Features.MealRecommendations.Orchestrators;
using NutritionService.Features.MealRecommendations.ViewModels;

namespace NutritionService.Features.MealRecommendations.Endpoints;

public static class MealRecommendationEndpoints
{
    public static IEndpointRouteBuilder MapMealRecommendationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/nutrition/recommendations")
            .RequireAuthorization()
            .WithTags("Meal Recommendations");

        group.MapGet("", async (
            [FromQuery] MealType? mealType,
            [FromQuery] int? limit,
            [FromServices] IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(
                new GetMealRecommendationsRequest(mealType, limit),
                cancellationToken);

            var response = EndpointResponse<GetMealRecommendationsResponseViewModel>.FromRequestResponse(
                result,
                dto => new GetMealRecommendationsResponseViewModel(
                    dto.Mode,
                    dto.IsPersonalized,
                    dto.Goal,
                    dto.EstimatedDailyCaloriesKcal,
                    dto.DailyCaloriesUnit,
                    dto.MissingDataReason,
                    dto.ActionGuidance,
                    dto.SingleMealDisclaimer,
                    dto.Items
                        .Select(item => new RecommendedMealItemViewModel(
                            item.MealId,
                            item.Name,
                            item.MealType,
                            item.Calories,
                            item.CaloriesUnit,
                            item.ProteinGrams,
                            item.ProteinUnit,
                            item.MealSlotReferenceKcal,
                            item.PercentOfDailyTarget,
                            item.Reason))
                        .ToList(),
                    dto.TotalCount));

            return Results.Json(response, statusCode: response.StatusCode);
        })
        .WithName("GetMealRecommendations")
        .Produces<EndpointResponse<GetMealRecommendationsResponseViewModel>>(StatusCodes.Status200OK)
        .Produces<EndpointResponse<object>>(StatusCodes.Status400BadRequest)
        .Produces<EndpointResponse<object>>(StatusCodes.Status401Unauthorized);

        return group;
    }
}
