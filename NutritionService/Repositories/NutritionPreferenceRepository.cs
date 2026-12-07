using Microsoft.EntityFrameworkCore;
using NutritionService.Data;
using NutritionService.Entities;
using NutritionService.Features.NutritionPreferences.Dtos;

namespace NutritionService.Repositories;

public sealed class NutritionPreferenceRepository(NutritionDbContext context)
    : GenericRepository<NutritionPreference>(context), INutritionPreferenceRepository
{
    public Task<NutritionPreferenceDto?> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return DbSet
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .Select(p => new NutritionPreferenceDto(
                p.Id,
                p.Goal,
                p.UpdatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<NutritionPreference?> GetTrackedByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return DbSet.FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
    }

    public Task<bool> ExistsByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return ExistsAsync(p => p.UserId == userId, cancellationToken);
    }
}
