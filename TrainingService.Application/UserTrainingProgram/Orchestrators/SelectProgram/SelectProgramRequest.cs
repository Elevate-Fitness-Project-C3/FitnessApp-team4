namespace TrainingService.Application.UserTrainingProgram.Orchestrators.SelectProgram;

public record SelectProgramRequest(
    Guid ProgramId,
    bool ConfirmWarnings
);