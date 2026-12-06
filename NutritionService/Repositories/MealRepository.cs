using Microsoft.EntityFrameworkCore;
using NutritionService.Data;
using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Features.Meals.Dtos;

namespace NutritionService.Repositories;

public sealed class MealRepository(NutritionDbContext context)
    : GenericRepository<Meal>(context), IMealRepository
{
    public Task<MealDto?> GetByIdAsync(
        Guid id,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsNoTracking().Where(m => m.Id == id);

        if (activeOnly)
        {
            query = query.Where(m => m.IsActive);
        }

        return query
            .Select(m => new MealDto(
                m.Id,
                m.Name,
                m.MealType,
                m.Calories,
                m.ProteinGrams,
                m.IsActive,
                m.UpdatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MealDto>> BrowseActiveAsync(
        MealType? mealType = null,
        string? searchTerm = null,
        int? maxCalories = null,
        CancellationToken cancellationToken = default)
    {
        // Normal catalog discovery strictly excludes inactive meals (NT-03 AC 02).
        var query = DbSet.AsNoTracking().Where(m => m.IsActive);

        if (mealType.HasValue)
        {
            query = query.Where(m => m.MealType == mealType.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var trimmedSearch = searchTerm.Trim();
            query = query.Where(m => m.Name.Contains(trimmedSearch));
        }

        if (maxCalories.HasValue)
        {
            query = query.Where(m => m.Calories <= maxCalories.Value);
        }

        return await query
            .OrderBy(m => m.MealType)
            .ThenBy(m => m.Calories)
            .ThenBy(m => m.Name)
            .Select(m => new MealDto(
                m.Id,
                m.Name,
                m.MealType,
                m.Calories,
                m.ProteinGrams,
                m.IsActive,
                m.UpdatedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsByNameAsync(
        string name,
        Guid? excludeMealId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim();

        return ExistsAsync(
            m => m.Name == normalizedName && (!excludeMealId.HasValue || m.Id != excludeMealId.Value),
            cancellationToken);
    }

    public void Deactivate(Meal meal)
    {
        ArgumentNullException.ThrowIfNull(meal);

        // Soft deactivation preserves existing meal identifiers (NT-03 AC 04).
        meal.IsActive = false;
        base.Update(meal);
    }
}
