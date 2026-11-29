using Ardalis.Result;
using MediatR;

namespace TrainingService.Application.Programs.Orchestrators.AddWorkoutToProgram;

public sealed record AddWorkoutToProgramOrchestrator(
    Guid ProgramId,
    Guid WorkoutId,
    int WeekNumber,
    int DayNumber
) : IRequest<Result<Guid>>;
