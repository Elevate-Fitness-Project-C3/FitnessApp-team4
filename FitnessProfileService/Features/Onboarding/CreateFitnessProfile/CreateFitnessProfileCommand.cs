using FitnessProfileService.Domain.Enums;
using MediatR;

namespace FitnessProfileService.Features.Onboarding.CreateFitnessProfile;

public record CreateFitnessProfileCommand(
    DateOnly DateOfBirth,
    Gender Gender,
    FitnessGoal FitnessGoal,
    PhysicalActivityLevel PhysicalActivityLevel
    ) : IRequest<Guid>;
