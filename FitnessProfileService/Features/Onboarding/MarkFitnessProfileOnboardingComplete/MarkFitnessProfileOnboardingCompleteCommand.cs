using MediatR;

namespace FitnessProfileService.Features.Onboarding.MarkFitnessProfileOnboardingComplete;

public record MarkFitnessProfileOnboardingCompleteCommand(
    Guid FitnessProfileId
    ) : IRequest;
