using MediatR;
using TrainingService.Application.Programs.Dtos;

namespace TrainingService.Application.ProgramWorkouts.Queries.GetProgramWorkoutsByProgramId;

public sealed record GetProgramWorkoutsByProgramIdQuery(Guid ProgramId)
    : IRequest<IReadOnlyList<ProgramWorkoutDto>>;
