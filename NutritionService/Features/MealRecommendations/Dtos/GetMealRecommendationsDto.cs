using NutritionService.Enums;

namespace NutritionService.Features.MealRecommendations.Dtos;

public sealed record GetMealRecommendationsDto(
    MealRecommendationMode Mode,
    bool IsPersonalized,
    NutritionGoal? Goal,
    int? EstimatedDailyCaloriesKcal,
    string? DailyCaloriesUnit,
    CalorieTargetUnavailableReason MissingDataReason,
    string? ActionGuidance,
    string SingleMealDisclaimer,
    IReadOnlyList<RecommendedMealItemDto> Items,
    int TotalCount);
