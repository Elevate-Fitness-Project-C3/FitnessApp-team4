using MediatR;

namespace FitnessProfileService.Features.BodyMeasurements.GetMyMeasurements;

public sealed record GetMyMeasurementsQuery : IRequest<IReadOnlyList<BodyMeasurementDto>>;
