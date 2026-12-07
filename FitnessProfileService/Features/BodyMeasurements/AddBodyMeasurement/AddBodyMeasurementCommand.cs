using MediatR;

namespace FitnessProfileService.Features.BodyMeasurements.AddBodyMeasurement;

public sealed record AddBodyMeasurementCommand(
    decimal HeightCm,
    decimal WeightKg
) : IRequest<Guid>;
