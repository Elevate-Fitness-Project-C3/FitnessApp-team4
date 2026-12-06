namespace NutritionService.Features.Meals.Dtos;

public sealed record MealStatusResultDto(
    Guid Id,
    string Name,
    bool IsActive,
    DateTime UpdatedAtUtc);
