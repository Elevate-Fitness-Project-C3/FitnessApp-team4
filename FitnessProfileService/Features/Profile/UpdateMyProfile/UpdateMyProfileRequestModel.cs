using FitnessProfileService.Domain.Enums;

namespace FitnessProfileService.Features.Profile.UpdateMyProfile;

public sealed record UpdateMyProfileRequestModel(
    Gender Gender,
    DateOnly DateOfBirth,
    FitnessGoal FitnessGoal,
    PhysicalActivityLevel PhysicalActivityLevel
);
