using TrainingService.Application.Common.Dtos;

namespace TrainingService.Application.Common.Interfaces;

public interface IFitnessProfileClient
{
    Task<FitnessProfileDto?> GetMyFitnessProfileAsync(
        CancellationToken cancellationToken = default);
}