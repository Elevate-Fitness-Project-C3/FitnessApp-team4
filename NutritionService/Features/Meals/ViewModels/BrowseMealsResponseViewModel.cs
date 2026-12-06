namespace NutritionService.Features.Meals.ViewModels;

public sealed record BrowseMealsResponseViewModel(
    IReadOnlyList<BrowseMealsItemViewModel> Items,
    int TotalCount);
