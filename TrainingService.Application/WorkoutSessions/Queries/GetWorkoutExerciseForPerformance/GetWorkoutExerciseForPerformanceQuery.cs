using MediatR;
using TrainingService.Application.WorkoutSessions.Dtos;

namespace TrainingService.Application.WorkoutSessions.Queries.GetWorkoutExerciseForPerformance;

public record GetWorkoutExerciseForPerformanceQuery(
    Guid WorkoutExerciseId,
    Guid WorkoutId
) : IRequest<WorkoutExerciseForPerformanceDto?>;