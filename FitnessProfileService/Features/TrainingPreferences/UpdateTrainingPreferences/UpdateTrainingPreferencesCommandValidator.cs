using FluentValidation;

namespace FitnessProfileService.Features.TrainingPreferences.UpdateTrainingPreferences;

public sealed class UpdateTrainingPreferencesCommandValidator : AbstractValidator<UpdateTrainingPreferencesCommand>
{

    public UpdateTrainingPreferencesCommandValidator()
    {
        RuleFor(x => x.TrainingExperienceLevel)
            .IsInEnum()
            .WithMessage("Invalid training experience level.");

        RuleFor(x => x.AvailableDaysPerWeek)
            .InclusiveBetween(1, 7)
            .WithMessage("Available days per week must be between 1 and 7.");
    }
}
