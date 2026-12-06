using NutritionService.Enums;

namespace NutritionService.Features.NutritionPreferences.Dtos;

public sealed record SetNutritionGoalResultDto(
    NutritionGoal Goal,
    DateTime UpdatedAtUtc,
    bool IsCreated);
