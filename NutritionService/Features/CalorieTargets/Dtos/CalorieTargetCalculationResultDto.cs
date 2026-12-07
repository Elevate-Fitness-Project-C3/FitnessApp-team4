using NutritionService.Enums;

namespace NutritionService.Features.CalorieTargets.Dtos;

public sealed record CalorieTargetCalculationResultDto(
    bool IsCalculable,
    NutritionGoal Goal,
    decimal BaselineTdeeKcal,
    int? EstimatedDailyCaloriesKcal,
    int? AdjustmentKcal,
    string Unit,
    bool IsGeneralEstimate,
    string Disclaimer,
    string? UnavailableGuidance = null);
