namespace NutritionService.Features.Meals.ViewModels;

public sealed record UpdateMealResponseViewModel(
    Guid Id,
    DateTime UpdatedAtUtc);
