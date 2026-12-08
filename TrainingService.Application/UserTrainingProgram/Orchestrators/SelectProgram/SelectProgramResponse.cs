namespace TrainingService.Application.UserTrainingProgram.Orchestrators.SelectProgram;

public record SelectProgramResponse(
    bool RequiresConfirmation,
    IReadOnlyList<string> Warnings,
    Guid? UserTrainingProgramId
);