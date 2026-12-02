using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.WorkoutSessions.Dtos;
using TrainingService.Domain.Workouts;

namespace TrainingService.Application.WorkoutSessions.Queries.GetWorkoutExercisesForSession;

public class GetWorkoutExercisesForSessionQueryHandler
    : IRequestHandler<GetWorkoutExercisesForSessionQuery, List<WorkoutExercisePerformanceDto>>
{
    private readonly IGenericRepository<WorkoutExercise> _repository;

    public GetWorkoutExercisesForSessionQueryHandler(
        IGenericRepository<WorkoutExercise> repository)
    {
        _repository = repository;
    }

    public async Task<List<WorkoutExercisePerformanceDto>> Handle(
        GetWorkoutExercisesForSessionQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.Get(x =>
                x.WorkoutId == request.WorkoutId &&
                !x.IsDeleted)
            .AsNoTracking()
            .OrderBy(x => x.Order)
            .Select(x => new WorkoutExercisePerformanceDto(
                x.Id,
                x.Exercise.Name,
                x.Exercise.TrackingType,
                x.Performances.Any(p => p.WorkoutSessionId == request.SessionId && !p.IsDeleted)
                    ? x.Performances
                        .Where(p => p.WorkoutSessionId == request.SessionId && !p.IsDeleted)
                        .Select(p => p.Status.ToString())
                        .First()
                    : "NotStarted",
                new PlannedWorkoutExerciseDto(
                    x.Sets,
                    x.Reps,
                    x.Duration
                ),
                x.Performances
                    .Where(p => p.WorkoutSessionId == request.SessionId && !p.IsDeleted)
                    .Select(p => new ActualWorkoutExerciseDto(
                        p.CompletedSets,
                        p.Reps,
                        p.DurationSeconds,
                        p.WeightKg,
                        p.DistanceMeters
                    ))
                    .FirstOrDefault()
            ))
            .ToListAsync(cancellationToken);
    }
}