using NutritionService.Enums;

namespace NutritionService.Features.Meals.ViewModels;

public sealed record CreateMealResponseViewModel(
    Guid Id,
    string Name,
    MealType MealType,
    int Calories,
    string CaloriesUnit,
    decimal ProteinGrams,
    string ProteinUnit,
    bool IsActive,
    DateTime UpdatedAtUtc);
