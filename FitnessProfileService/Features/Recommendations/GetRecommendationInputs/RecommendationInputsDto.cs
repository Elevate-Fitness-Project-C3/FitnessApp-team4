using FitnessProfileService.Domain.Enums;

namespace FitnessProfileService.Features.Recommendations.GetRecommendationInputs;


public enum RecommendationProfileStatus
{
    Ready = 1,
    OnboardingIncomplete = 2,
    PreferencesIncomplete = 3
}

public sealed record RecommendationInputsDto(
    RecommendationProfileStatus Status,
    FitnessGoal? PrimaryGoal,
    TrainingExperienceLevel? TrainingExperienceLevel,
    int? AvailableDaysPerWeek
    );

