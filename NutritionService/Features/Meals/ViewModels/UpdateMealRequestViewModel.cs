using NutritionService.Enums;

namespace NutritionService.Features.Meals.ViewModels;

public sealed record UpdateMealRequestViewModel(
    string Name,
    MealType MealType,
    int Calories,
    decimal ProteinGrams);
