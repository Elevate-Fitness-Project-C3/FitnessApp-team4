using FitnessProfileService.Domain.Enums;

namespace FitnessProfileService.Features.Onboarding.CompleteFitnessOnboarding
{
    public record CompleteFitnessOnboardingRequestModel(
        DateOnly DateOfBirth,
        Gender Gender,
        decimal HeightCm,
        decimal WeightKg,
        FitnessGoal FitnessGoal,
        PhysicalActivityLevel PhysicalActivityLevel
        );
}
