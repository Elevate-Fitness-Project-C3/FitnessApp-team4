namespace NutritionService.Features.Meals.ViewModels;

public sealed record DeactivateMealResponseViewModel(
    Guid Id,
    string Name,
    bool IsActive,
    DateTime UpdatedAtUtc);
