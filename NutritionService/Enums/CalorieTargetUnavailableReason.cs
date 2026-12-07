namespace NutritionService.Enums;

public enum CalorieTargetUnavailableReason
{
    None = 0,
    NutritionGoalNotSet = 1,
    ProfileIncomplete = 2,
    TdeeOutdated = 3,
    TdeeUnavailable = 4,
    FitnessProfileServiceUnavailable = 5,
    BelowMinimumSafeCalories = 6
}
