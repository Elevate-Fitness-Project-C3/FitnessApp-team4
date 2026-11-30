using MediatR;

namespace FitnessProfileService.Features.Onboarding.AddInitialBodyMeasurement;

public record AddInitialBodyMeasurementCommand(
    Guid FitnessProfileId,
    decimal HeightCm,
    decimal WeightKg
    ) : IRequest<Guid>;
