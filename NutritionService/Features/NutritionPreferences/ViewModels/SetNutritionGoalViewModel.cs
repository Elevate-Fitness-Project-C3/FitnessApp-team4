using NutritionService.Enums;

namespace NutritionService.Features.NutritionPreferences.ViewModels;

public sealed record SetNutritionGoalViewModel(
    NutritionGoal Goal,
    DateTime UpdatedAtUtc,
    bool IsCreated);
