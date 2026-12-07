namespace NutritionService.Features.Meals.ViewModels;

public sealed record CreateMealResponseViewModel(
    Guid Id,
    DateTime CreatedAtUtc);
