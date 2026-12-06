namespace NutritionService.Features.Meals.ViewModels;

public sealed record ActivateMealResponseViewModel(
    Guid Id,
    string Name,
    bool IsActive,
    DateTime UpdatedAtUtc);
