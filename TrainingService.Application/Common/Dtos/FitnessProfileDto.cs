using TrainingService.Application.Common.Enums;

namespace TrainingService.Application.Common.Dtos;
 
public record FitnessProfileDto(
    bool IsOnboardingComplete,
    FitnessProfileGoal? FitnessGoal,
    FitnessProfileExperienceLevel? TrainingExperienceLevel,
    int? AvailableDaysPerWeek
);