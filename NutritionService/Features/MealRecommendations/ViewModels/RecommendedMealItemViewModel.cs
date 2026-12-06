using NutritionService.Enums;

namespace NutritionService.Features.MealRecommendations.ViewModels;

public sealed record RecommendedMealItemViewModel(
    Guid MealId,
    string Name,
    MealType MealType,
    int Calories,
    string CaloriesUnit,
    decimal ProteinGrams,
    string ProteinUnit,
    int? MealSlotReferenceKcal,
    decimal? PercentOfDailyTarget,
    string Reason);
