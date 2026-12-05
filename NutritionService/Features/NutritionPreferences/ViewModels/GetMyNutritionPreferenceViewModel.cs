using NutritionService.Enums;

namespace NutritionService.Features.NutritionPreferences.ViewModels;

public sealed record GetMyNutritionPreferenceViewModel(
    bool HasPreference,
    NutritionGoal? Goal,
    DateTime? UpdatedAtUtc,
    string? Prompt);
