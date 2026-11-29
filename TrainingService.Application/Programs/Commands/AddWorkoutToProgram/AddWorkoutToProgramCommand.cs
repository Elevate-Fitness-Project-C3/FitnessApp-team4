using Ardalis.Result;
using MediatR;

namespace TrainingService.Application.Programs.Commands.AddWorkoutToProgram;

public sealed record AddWorkoutToProgramCommand(
    Guid ProgramId,
    Guid WorkoutId,
    int WeekNumber,
    int DayNumber
) : IRequest<Result<Guid>>;
