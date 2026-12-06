using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Features.Meals.Dtos;
using NutritionService.Repositories;

namespace NutritionService.Tests.Features.Meals;

internal sealed class InMemoryMealRepository : IMealRepository
{
    private readonly List<Meal> _store = [];

    public IReadOnlyList<Meal> All => _store;

    public Task<MealDto?> GetByIdAsync(Guid id, bool activeOnly = true, CancellationToken cancellationToken = default)
    {
        var meal = _store.FirstOrDefault(m => m.Id == id && (!activeOnly || m.IsActive));
        return Task.FromResult(meal is null ? null : ToDto(meal));
    }

    public Task<Meal?> GetTrackedByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_store.FirstOrDefault(m => m.Id == id));

    public Task<IReadOnlyList<MealDto>> BrowseActiveAsync(
        MealType? mealType = null,
        string? searchTerm = null,
        int? maxCalories = null,
        CancellationToken cancellationToken = default)
    {
        var query = _store.Where(m => m.IsActive);

        if (mealType.HasValue)
        {
            query = query.Where(m => m.MealType == mealType.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(m => m.Name.Contains(searchTerm.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (maxCalories.HasValue)
        {
            query = query.Where(m => m.Calories <= maxCalories.Value);
        }

        IReadOnlyList<MealDto> result = query
            .OrderBy(m => m.MealType)
            .ThenBy(m => m.Calories)
            .ThenBy(m => m.Name)
            .Select(ToDto)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<bool> ExistsByNameAsync(string name, Guid? excludeMealId = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(_store.Any(m =>
            string.Equals(m.Name, name.Trim(), StringComparison.OrdinalIgnoreCase) &&
            (!excludeMealId.HasValue || m.Id != excludeMealId.Value)));

    public void Add(Meal meal)
    {
        if (meal.Id == Guid.Empty)
        {
            meal.Id = Guid.NewGuid();
        }

        meal.CreatedAtUtc = DateTime.UtcNow;
        meal.UpdatedAtUtc = meal.CreatedAtUtc;
        _store.Add(meal);
    }

    public void Update(Meal meal) => meal.UpdatedAtUtc = DateTime.UtcNow;

    public void Deactivate(Meal meal)
    {
        meal.IsActive = false;
        meal.UpdatedAtUtc = DateTime.UtcNow;
    }

    private static MealDto ToDto(Meal m) =>
        new(m.Id, m.Name, m.MealType, m.Calories, m.ProteinGrams, m.IsActive, m.UpdatedAtUtc);
}
