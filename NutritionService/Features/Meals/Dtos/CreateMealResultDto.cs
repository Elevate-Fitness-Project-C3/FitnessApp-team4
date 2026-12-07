namespace NutritionService.Features.Meals.Dtos;

public sealed record CreateMealResultDto(
    Guid Id,
    DateTime CreatedAtUtc);
