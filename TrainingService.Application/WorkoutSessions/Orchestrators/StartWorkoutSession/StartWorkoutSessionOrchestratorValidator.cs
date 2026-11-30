using FluentValidation;

namespace TrainingService.Application.WorkoutSessions.Orchestrators.StartWorkoutSession;

public class StartWorkoutSessionOrchestratorValidator
    : AbstractValidator<StartWorkoutSessionOrchestrator>
{
    public StartWorkoutSessionOrchestratorValidator()
    {
        RuleFor(x => x.ProgramWorkoutId)
            .NotEmpty()
            .WithMessage("ProgramWorkoutId is required.");
    }
}