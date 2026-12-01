using FluentValidation;

namespace TrainingService.Application.UserTrainingProgram.Orchestrators.StartUserTrainingProgram;

public class StartUserTrainingProgramOrchestratorValidator
    : AbstractValidator<StartUserTrainingProgramOrchestrator>
{
    public StartUserTrainingProgramOrchestratorValidator()
    {
        RuleFor(x => x.ProgramId)
            .NotEmpty()
            .WithMessage("ProgramId is required.");
    }
}