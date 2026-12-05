namespace NutritionService.Common.Integrations.FitnessProfile;

public interface IFitnessProfileClient
{
    Task<FitnessProfileTdeeResultDto> GetCurrentTdeeAsync(CancellationToken cancellationToken);
}
