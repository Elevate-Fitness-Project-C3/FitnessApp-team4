using Ardalis.Result;
using MediatR;

namespace TrainingService.Application.UserTrainingProgram.Orchestrators.GetActiveProgramSchedule;

public sealed record GetActiveProgramScheduleOrchestrator
    : IRequest<Result<ActiveProgramScheduleDto>>;
