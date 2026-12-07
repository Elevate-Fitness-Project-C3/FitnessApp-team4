using NutritionService.Entities;
using NutritionService.Features.NutritionPreferences.Dtos;
using NutritionService.Repositories;

namespace NutritionService.Tests.Features.NutritionPreferences;

internal sealed class InMemoryNutritionPreferenceRepository : INutritionPreferenceRepository
{
    private readonly List<NutritionPreference> _store = [];

    public IReadOnlyList<NutritionPreference> All => _store;

    public Task<NutritionPreferenceDto?> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var match = _store.FirstOrDefault(p => p.UserId == userId);

        return Task.FromResult(match is null
            ? null
            : new NutritionPreferenceDto(match.Id, match.Goal, match.UpdatedAtUtc));
    }

    public Task<NutritionPreference?> GetTrackedByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_store.FirstOrDefault(p => p.UserId == userId));
    }

    public Task<bool> ExistsByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_store.Any(p => p.UserId == userId));
    }

    public void Add(NutritionPreference preference)
    {
        _store.Add(preference);
    }

    public void Update(NutritionPreference preference)
    {
        preference.UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Detach(NutritionPreference preference)
    {
        _store.Remove(preference);
    }
}
