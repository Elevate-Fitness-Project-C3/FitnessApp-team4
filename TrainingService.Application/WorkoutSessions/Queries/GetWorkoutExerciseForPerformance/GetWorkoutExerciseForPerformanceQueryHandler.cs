using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.WorkoutSessions.Dtos;
using TrainingService.Domain.Workouts;

namespace TrainingService.Application.WorkoutSessions.Queries.GetWorkoutExerciseForPerformance;

public class GetWorkoutExerciseForPerformanceQueryHandler
    : IRequestHandler<GetWorkoutExerciseForPerformanceQuery, WorkoutExerciseForPerformanceDto?>
{
    private readonly IGenericRepository<WorkoutExercise> _repository;

    public GetWorkoutExerciseForPerformanceQueryHandler(
        IGenericRepository<WorkoutExercise> repository)
    {
        _repository = repository;
    }

    public async Task<WorkoutExerciseForPerformanceDto?> Handle(
        GetWorkoutExerciseForPerformanceQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.Get(x =>
                x.Id == request.WorkoutExerciseId &&
                x.WorkoutId == request.WorkoutId &&
                !x.IsDeleted &&
                !x.Exercise.IsDeleted)
            .AsNoTracking()
            .Select(x => new WorkoutExerciseForPerformanceDto(
                x.Id,
                x.Exercise.TrackingType))
            .FirstOrDefaultAsync(cancellationToken);
    }
}