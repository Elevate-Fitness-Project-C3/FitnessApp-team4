using NutritionService.Enums;

namespace NutritionService.Features.CalorieTargets.ViewModels;

public sealed record GetDailyCalorieTargetViewModel(
    CalorieTargetStatus Status,
    CalorieTargetUnavailableReason UnavailableReason,
    NutritionGoal? Goal,
    decimal? BaselineTdeeKcal,
    int? EstimatedDailyCaloriesKcal,
    int? AdjustmentKcal,
    string? Unit,
    bool IsGeneralEstimate,
    string? Disclaimer,
    string? ActionGuidance,
    DateTime? TdeeCalculatedAtUtc);
