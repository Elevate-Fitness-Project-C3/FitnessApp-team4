using FitnessProfileService.Domain.Enums;
using FitnessProfileService.Features.BodyMeasurements;

namespace FitnessProfileService.Features.Profile.GetMyProfile;

public sealed record FitnessProfileDto(
    Gender Gender,
    DateOnly DateOfBirth,
    FitnessGoal FitnessGoal,
    PhysicalActivityLevel PhysicalActivityLevel,
    TrainingExperienceLevel? TrainingExperienceLevel,
    int? AvailableDaysPerWeek,
    bool IsOnboardingComplete,
    BodyMeasurementDto? LatestMeasurement
);