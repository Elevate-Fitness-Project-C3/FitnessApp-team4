using NutritionService.Enums;

namespace NutritionService.Features.Meals.ViewModels;

public sealed record BrowseMealsItemViewModel(
    Guid Id,
    string Name,
    MealType MealType,
    int Calories,
    string CaloriesUnit,
    decimal ProteinGrams,
    string ProteinUnit);
