using MediatR;

namespace FitnessProfileService.Features.Recommendations.GetRecommendationInputs;

public sealed record GetRecommendationInputsQuery : IRequest<RecommendationInputsDto>;
