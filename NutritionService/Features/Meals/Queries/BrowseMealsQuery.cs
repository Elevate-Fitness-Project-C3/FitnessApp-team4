using MediatR;
using NutritionService.Common.Responses;
using NutritionService.Enums;
using NutritionService.Features.Meals.Dtos;
using NutritionService.Repositories;

namespace NutritionService.Features.Meals.Queries;

public sealed record BrowseMealsQuery(
    MealType? MealType,
    string? Search,
    int? MaxCalories)
    : IRequest<RequestResponse<BrowseMealsResultDto>>;

public sealed class BrowseMealsQueryHandler(IMealRepository repository)
    : IRequestHandler<BrowseMealsQuery, RequestResponse<BrowseMealsResultDto>>
{
    public async Task<RequestResponse<BrowseMealsResultDto>> Handle(
        BrowseMealsQuery request,
        CancellationToken cancellationToken)
    {
        // The repository only ever returns active meals (NT-03 AC 02).
        var meals = await repository.BrowseActiveAsync(
            request.MealType,
            request.Search,
            request.MaxCalories,
            cancellationToken);

        var items = meals.Select(MealDetailsDto.FromDto).ToList();

        var message = items.Count == 0
            ? "No active meals matched your search."
            : "Meals retrieved successfully.";

        return RequestResponse<BrowseMealsResultDto>.Ok(
            new BrowseMealsResultDto(items, items.Count),
            message);
    }
}
