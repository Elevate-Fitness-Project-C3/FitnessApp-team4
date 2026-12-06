using FitnessProfileService.Domain.Enums;
using MediatR;

namespace FitnessProfileService.Features.TrainingPreferences.UpdateTrainingPreferences;

public sealed record UpdateTrainingPreferencesCommand(
    TrainingExperienceLevel TrainingExperienceLevel,
    int AvailableDaysPerWeek
    ) : IRequest;
