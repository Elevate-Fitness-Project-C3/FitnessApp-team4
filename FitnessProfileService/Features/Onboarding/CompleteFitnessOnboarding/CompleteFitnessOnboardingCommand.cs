using FitnessProfileService.Domain.Enums;
using MediatR;

namespace FitnessProfileService.Features.Onboarding.CompleteFitnessOnboarding;

public record CompleteFitnessOnboardingCommand(
    DateOnly DateOfBirth,
    Gender Gender,
    decimal HeightCm,
    decimal WeightKg,
    FitnessGoal FitnessGoal,
    PhysicalActivityLevel PhysicalActivityLevel
) : IRequest;
