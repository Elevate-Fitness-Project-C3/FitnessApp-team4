using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Features.Meals.Dtos;

namespace NutritionService.Repositories;

public interface IMealRepository
{
    Task<MealDto?> GetByIdAsync(
        Guid id,
        bool activeOnly = true,
        CancellationToken cancellationToken = default);

    Task<Meal?> GetTrackedByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MealDto>> BrowseActiveAsync(
        MealType? mealType = null,
        string? searchTerm = null,
        int? maxCalories = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(
        string name,
        Guid? excludeMealId = null,
        CancellationToken cancellationToken = default);

    void Add(Meal meal);

    void Update(Meal meal);

    void Deactivate(Meal meal);
}
