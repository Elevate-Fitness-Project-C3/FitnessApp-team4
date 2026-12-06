using MediatR;
using Microsoft.AspNetCore.Mvc;
using NutritionService.Common.Authentication;
using NutritionService.Common.Responses;
using NutritionService.Enums;
using NutritionService.Features.Meals.Commands;
using NutritionService.Features.Meals.Queries;
using NutritionService.Features.Meals.ViewModels;

namespace NutritionService.Features.Meals.Endpoints;

public static class MealEndpoints
{
    public static IEndpointRouteBuilder MapMealEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/nutrition/meals")
            .RequireAuthorization()
            .WithTags("Meals");

        // ---------- Read endpoints: any authenticated user ----------

        group.MapGet("", async (
            [FromQuery] MealType? mealType,
            [FromQuery] string? search,
            [FromQuery] int? maxCalories,
            [FromServices] IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(
                new BrowseMealsQuery(mealType, search, maxCalories),
                cancellationToken);

            var response = EndpointResponse<BrowseMealsResponseViewModel>.FromRequestResponse(
                result,
                dto => new BrowseMealsResponseViewModel(
                    dto.Items
                        .Select(m => new BrowseMealsItemViewModel(
                            m.Id,
                            m.Name,
                            m.MealType,
                            m.Calories,
                            m.CaloriesUnit,
                            m.ProteinGrams,
                            m.ProteinUnit))
                        .ToList(),
                    dto.TotalCount));

            return Results.Json(response, statusCode: response.StatusCode);
        })
        .WithName("BrowseMeals")
        .Produces<EndpointResponse<BrowseMealsResponseViewModel>>(StatusCodes.Status200OK)
        .Produces<EndpointResponse<object>>(StatusCodes.Status400BadRequest)
        .Produces<EndpointResponse<object>>(StatusCodes.Status401Unauthorized);

        group.MapGet("/{id:guid}", async (
            Guid id,
            [FromServices] IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetMealByIdQuery(id), cancellationToken);

            var response = EndpointResponse<GetMealByIdResponseViewModel>.FromRequestResponse(
                result,
                dto => new GetMealByIdResponseViewModel(
                    dto.Id,
                    dto.Name,
                    dto.MealType,
                    dto.Calories,
                    dto.CaloriesUnit,
                    dto.ProteinGrams,
                    dto.ProteinUnit,
                    dto.UpdatedAtUtc));

            return Results.Json(response, statusCode: response.StatusCode);
        })
        .WithName("GetMealById")
        .Produces<EndpointResponse<GetMealByIdResponseViewModel>>(StatusCodes.Status200OK)
        .Produces<EndpointResponse<object>>(StatusCodes.Status401Unauthorized)
        .Produces<EndpointResponse<object>>(StatusCodes.Status404NotFound);

        // ---------- Write endpoints: Admin only ----------

        group.MapPost("", async (
            [FromBody] CreateMealRequestViewModel request,
            [FromServices] IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(
                new CreateMealCommand(request.Name, request.MealType, request.Calories, request.ProteinGrams),
                cancellationToken);

            var response = EndpointResponse<CreateMealResponseViewModel>.FromRequestResponse(
                result,
                dto => new CreateMealResponseViewModel(
                    dto.Id,
                    dto.Name,
                    dto.MealType,
                    dto.Calories,
                    dto.CaloriesUnit,
                    dto.ProteinGrams,
                    dto.ProteinUnit,
                    dto.IsActive,
                    dto.UpdatedAtUtc),
                StatusCodes.Status201Created);

            return Results.Json(response, statusCode: response.StatusCode);
        })
        .RequireAuthorization(AuthorizationPolicies.AdminOnly)
        .WithName("CreateMeal")
        .Produces<EndpointResponse<CreateMealResponseViewModel>>(StatusCodes.Status201Created)
        .Produces<EndpointResponse<object>>(StatusCodes.Status400BadRequest)
        .Produces<EndpointResponse<object>>(StatusCodes.Status401Unauthorized)
        .Produces<EndpointResponse<object>>(StatusCodes.Status403Forbidden)
        .Produces<EndpointResponse<object>>(StatusCodes.Status409Conflict);

        group.MapPut("/{id:guid}", async (
            Guid id,
            [FromBody] UpdateMealRequestViewModel request,
            [FromServices] IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(
                new UpdateMealCommand(id, request.Name, request.MealType, request.Calories, request.ProteinGrams),
                cancellationToken);

            var response = EndpointResponse<UpdateMealResponseViewModel>.FromRequestResponse(
                result,
                dto => new UpdateMealResponseViewModel(
                    dto.Id,
                    dto.Name,
                    dto.MealType,
                    dto.Calories,
                    dto.CaloriesUnit,
                    dto.ProteinGrams,
                    dto.ProteinUnit,
                    dto.IsActive,
                    dto.UpdatedAtUtc));

            return Results.Json(response, statusCode: response.StatusCode);
        })
        .RequireAuthorization(AuthorizationPolicies.AdminOnly)
        .WithName("UpdateMeal")
        .Produces<EndpointResponse<UpdateMealResponseViewModel>>(StatusCodes.Status200OK)
        .Produces<EndpointResponse<object>>(StatusCodes.Status400BadRequest)
        .Produces<EndpointResponse<object>>(StatusCodes.Status401Unauthorized)
        .Produces<EndpointResponse<object>>(StatusCodes.Status403Forbidden)
        .Produces<EndpointResponse<object>>(StatusCodes.Status404NotFound)
        .Produces<EndpointResponse<object>>(StatusCodes.Status409Conflict);

        // DELETE is a soft delete: the row stays in the table with IsActive = false.
        group.MapDelete("/{id:guid}", async (
            Guid id,
            [FromServices] IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new DeactivateMealCommand(id), cancellationToken);

            var response = EndpointResponse<DeactivateMealResponseViewModel>.FromRequestResponse(
                result,
                dto => new DeactivateMealResponseViewModel(
                    dto.Id,
                    dto.Name,
                    dto.IsActive,
                    dto.UpdatedAtUtc));

            return Results.Json(response, statusCode: response.StatusCode);
        })
        .RequireAuthorization(AuthorizationPolicies.AdminOnly)
        .WithName("DeactivateMeal")
        .Produces<EndpointResponse<DeactivateMealResponseViewModel>>(StatusCodes.Status200OK)
        .Produces<EndpointResponse<object>>(StatusCodes.Status401Unauthorized)
        .Produces<EndpointResponse<object>>(StatusCodes.Status403Forbidden)
        .Produces<EndpointResponse<object>>(StatusCodes.Status404NotFound);

        group.MapPatch("/{id:guid}/activate", async (
            Guid id,
            [FromServices] IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new ActivateMealCommand(id), cancellationToken);

            var response = EndpointResponse<ActivateMealResponseViewModel>.FromRequestResponse(
                result,
                dto => new ActivateMealResponseViewModel(
                    dto.Id,
                    dto.Name,
                    dto.IsActive,
                    dto.UpdatedAtUtc));

            return Results.Json(response, statusCode: response.StatusCode);
        })
        .RequireAuthorization(AuthorizationPolicies.AdminOnly)
        .WithName("ActivateMeal")
        .Produces<EndpointResponse<ActivateMealResponseViewModel>>(StatusCodes.Status200OK)
        .Produces<EndpointResponse<object>>(StatusCodes.Status401Unauthorized)
        .Produces<EndpointResponse<object>>(StatusCodes.Status403Forbidden)
        .Produces<EndpointResponse<object>>(StatusCodes.Status404NotFound);

        return group;
    }
}
