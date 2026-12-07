using FitnessProfileService.Domain.Enums;
using MediatR;

namespace FitnessProfileService.Features.Profile.UpdateMyProfile;

public sealed record UpdateMyProfileCommand(
    Gender Gender,
    DateOnly DateOfBirth,
    FitnessGoal FitnessGoal,
    PhysicalActivityLevel PhysicalActivityLevel
) : IRequest;
