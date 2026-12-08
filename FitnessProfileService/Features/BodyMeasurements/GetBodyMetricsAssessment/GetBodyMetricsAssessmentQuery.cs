using MediatR;

namespace FitnessProfileService.Features.BodyMeasurements.GetBodyMetricsAssessment;

public sealed record GetBodyMetricsAssessmentQuery
    : IRequest<BodyMetricsAssessmentDto>;