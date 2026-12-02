using MediatR;
using TrainingService.Application.WorkoutSessions.Dtos;

namespace TrainingService.Application.WorkoutSessions.Queries.GetWorkoutExercisesForSession;

public record GetWorkoutExercisesForSessionQuery(
    Guid SessionId,
    Guid WorkoutId
) : IRequest<List<WorkoutExercisePerformanceDto>>;