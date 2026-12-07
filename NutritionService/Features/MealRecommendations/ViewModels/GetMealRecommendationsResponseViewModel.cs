using NutritionService.Enums;

namespace NutritionService.Features.MealRecommendations.ViewModels;

public sealed record GetMealRecommendationsResponseViewModel(
    MealRecommendationMode Mode,
    bool IsPersonalized,
    NutritionGoal? Goal,
    int? EstimatedDailyCaloriesKcal,
    string? DailyCaloriesUnit,
    CalorieTargetUnavailableReason MissingDataReason,
    string? ActionGuidance,
    string SingleMealDisclaimer,
    IReadOnlyList<RecommendedMealItemViewModel> Items,
    int TotalCount);
