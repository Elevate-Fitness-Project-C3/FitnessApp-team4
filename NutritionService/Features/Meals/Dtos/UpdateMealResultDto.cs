namespace NutritionService.Features.Meals.Dtos;

public sealed record UpdateMealResultDto(
    Guid Id,
    DateTime UpdatedAtUtc);
