using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.Programs.Dtos;
using TrainingService.Domain.Programs;

namespace TrainingService.Application.ProgramWorkouts.Queries.GetProgramWorkoutsByProgramId;

public sealed class GetProgramWorkoutsByProgramIdQueryHandler
    : IRequestHandler<GetProgramWorkoutsByProgramIdQuery, IReadOnlyList<ProgramWorkoutDto>>
{
    private readonly IGenericRepository<ProgramWorkout> _repository;

    public GetProgramWorkoutsByProgramIdQueryHandler(
        IGenericRepository<ProgramWorkout> repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ProgramWorkoutDto>> Handle(
        GetProgramWorkoutsByProgramIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository
            .Get(pw =>
                pw.ProgramId == request.ProgramId &&
                !pw.IsDeleted &&
                !pw.Workout.IsDeleted)
            .AsNoTracking()
            .OrderBy(pw => pw.WeekNumber)
            .ThenBy(pw => pw.DayNumber)
            .Select(pw => new ProgramWorkoutDto(
                pw.Id,
                pw.WorkoutId,
                pw.Workout.Title,
                pw.Workout.Difficulty,
                pw.Workout.EstimatedDuration,
                pw.WeekNumber,
                pw.DayNumber
            ))
            .ToListAsync(cancellationToken);
    }
}
