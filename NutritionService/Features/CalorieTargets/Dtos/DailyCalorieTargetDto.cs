using NutritionService.Enums;

namespace NutritionService.Features.CalorieTargets.Dtos;

public sealed record DailyCalorieTargetDto(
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
