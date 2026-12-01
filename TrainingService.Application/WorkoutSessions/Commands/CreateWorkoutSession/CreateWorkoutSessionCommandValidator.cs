using FluentValidation;

namespace TrainingService.Application.WorkoutSessions.Commands.CreateWorkoutSession;

public class CreateWorkoutSessionCommandValidator
    : AbstractValidator<CreateWorkoutSessionCommand>
{
    public CreateWorkoutSessionCommandValidator()
    {
        RuleFor(x => x.UserTrainingProgramId)
            .NotEmpty()
            .WithMessage("UserTrainingProgramId is required.");

        RuleFor(x => x.ProgramWorkoutId)
            .NotEmpty()
            .WithMessage("ProgramWorkoutId is required.");
    }
}