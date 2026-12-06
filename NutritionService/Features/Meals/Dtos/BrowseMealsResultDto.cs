namespace NutritionService.Features.Meals.Dtos;

public sealed record BrowseMealsResultDto(
    IReadOnlyList<MealDetailsDto> Items,
    int TotalCount);
