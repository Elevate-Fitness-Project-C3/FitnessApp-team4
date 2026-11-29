using FluentValidation;

namespace TrainingService.Application.Programs.Commands.AddWorkoutToProgram;

public sealed class AddWorkoutToProgramCommandValidator
    : AbstractValidator<AddWorkoutToProgramCommand>
{
    public AddWorkoutToProgramCommandValidator()
    {
        RuleFor(x => x.ProgramId)
            .NotEmpty()
            .WithMessage("Program ID is required.");

        RuleFor(x => x.WorkoutId)
            .NotEmpty()
            .WithMessage("Workout ID is required.");

        RuleFor(x => x.WeekNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Week number must be greater than or equal to 1.");

        RuleFor(x => x.DayNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Day number must be greater than or equal to 1.");
    }
}
