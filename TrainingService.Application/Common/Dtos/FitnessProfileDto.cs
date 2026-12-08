using TrainingService.Application.Common.Enums;

namespace TrainingService.Application.Common.Dtos;

public enum RecommendationProfileStatus
{
    Ready = 1,
    OnboardingIncomplete = 2,
    PreferencesIncomplete = 3
}

public record FitnessProfileDto(
    RecommendationProfileStatus Status,
    FitnessProfileGoal? PrimaryGoal,
    FitnessProfileExperienceLevel? TrainingExperienceLevel,
    int? AvailableDaysPerWeek
);
