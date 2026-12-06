using NutritionService.Enums;

namespace NutritionService.Features.Meals.ViewModels;

public sealed record GetMealByIdResponseViewModel(
    Guid Id,
    string Name,
    MealType MealType,
    int Calories,
    string CaloriesUnit,
    decimal ProteinGrams,
    string ProteinUnit,
    DateTime UpdatedAtUtc);
