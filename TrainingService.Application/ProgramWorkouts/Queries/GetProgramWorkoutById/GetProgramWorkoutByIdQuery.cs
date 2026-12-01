using Ardalis.Result;
using MediatR;
using TrainingService.Application.Programs.Dtos;

namespace TrainingService.Application.ProgramWorkouts.Queries.GetProgramWorkoutById;

public record GetProgramWorkoutByIdQuery(
    Guid ProgramWorkoutId,
    Guid ProgramId
) : IRequest<Result<Guid?>>;