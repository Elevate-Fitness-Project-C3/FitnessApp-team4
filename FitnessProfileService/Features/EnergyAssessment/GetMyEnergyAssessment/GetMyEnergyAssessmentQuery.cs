using MediatR;

namespace FitnessProfileService.Features.EnergyAssessment.GetMyEnergyAssessment;

public sealed record GetMyEnergyAssessmentQuery
    : IRequest<EnergyAssessmentDto>;
