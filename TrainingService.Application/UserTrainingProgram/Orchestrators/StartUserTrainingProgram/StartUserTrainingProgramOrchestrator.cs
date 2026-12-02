using Ardalis.Result;
using MediatR;

namespace TrainingService.Application.UserTrainingProgram.Orchestrators.StartUserTrainingProgram;

public record StartUserTrainingProgramOrchestrator(Guid ProgramId)
    : IRequest<Result<Guid>>;