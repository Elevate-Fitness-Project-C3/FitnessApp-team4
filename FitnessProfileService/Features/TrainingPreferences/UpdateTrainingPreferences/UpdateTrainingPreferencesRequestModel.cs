using FitnessProfileService.Domain.Enums;

namespace FitnessProfileService.Features.TrainingPreferences.UpdateTrainingPreferences;

public sealed record UpdateTrainingPreferencesRequestModel(
    TrainingExperienceLevel TrainingExperienceLevel,
    int AvailableDaysPerWeek
    );

