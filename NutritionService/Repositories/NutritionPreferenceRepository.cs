using Microsoft.EntityFrameworkCore;
using NutritionService.Data;
using NutritionService.Entities;
using NutritionService.Features.NutritionPreferences.Dtos;

namespace NutritionService.Repositories;

public sealed class NutritionPreferenceRepository(NutritionDbContext context) : INutritionPreferenceRepository
{
    public Task<NutritionPreferenceDto?> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return context.NutritionPreferences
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
        return context.NutritionPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
    }

    public void Add(NutritionPreference preference)
    {
        context.NutritionPreferences.Add(preference);
    }
}
