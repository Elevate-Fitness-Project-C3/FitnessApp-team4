using NutritionService.Enums;

namespace NutritionService.Features.NutritionPreferences.Dtos;

public sealed record GetMyNutritionPreferenceDto(
    bool HasPreference,
    NutritionGoal? Goal,
    DateTime? UpdatedAtUtc,
    string? Prompt);
