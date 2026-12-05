using NutritionService.Enums;

namespace NutritionService.Features.Meals.Dtos;

public sealed record MealDto(
    Guid Id,
    string Name,
    MealType MealType,
    int Calories,
    decimal ProteinGrams,
    bool IsActive,
    DateTime UpdatedAtUtc);
