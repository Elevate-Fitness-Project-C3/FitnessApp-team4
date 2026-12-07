using MediatR;

namespace FitnessProfileService.Features.BodyMeasurements.GetLatestMeasurement;

public sealed record GetLatestMeasurementQuery : IRequest<BodyMeasurementDto?>;
