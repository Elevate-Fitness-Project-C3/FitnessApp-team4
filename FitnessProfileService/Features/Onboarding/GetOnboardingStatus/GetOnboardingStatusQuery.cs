using MediatR;

namespace FitnessProfileService.Features.Onboarding.GetOnboardingStatus
{
    public record GetOnboardingStatusQuery : IRequest<OnboardingStatusDto>;
    
}
