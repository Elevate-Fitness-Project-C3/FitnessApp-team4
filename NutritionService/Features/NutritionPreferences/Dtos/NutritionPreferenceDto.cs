using NutritionService.Enums;

namespace NutritionService.Features.NutritionPreferences.Dtos;

public sealed record NutritionPreferenceDto(
    Guid Id,
    NutritionGoal Goal,
    DateTime UpdatedAtUtc);
