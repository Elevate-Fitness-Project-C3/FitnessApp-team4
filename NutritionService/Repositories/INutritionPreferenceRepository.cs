using NutritionService.Entities;
using NutritionService.Features.NutritionPreferences.Dtos;

namespace NutritionService.Repositories;

public interface INutritionPreferenceRepository
{
    Task<NutritionPreferenceDto?> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<NutritionPreference?> GetTrackedByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default);

    void Add(NutritionPreference preference);

    void Update(NutritionPreference preference);

    void Detach(NutritionPreference preference);
}
