using Ardalis.Result;
using MediatR;

namespace TrainingService.Application.UserTrainingProgram.Orchestrators.SelectProgram;

public record SelectProgramOrchestrator(
    Guid ProgramId,
    bool ConfirmWarnings
) : IRequest<Result<SelectProgramResponse>>;