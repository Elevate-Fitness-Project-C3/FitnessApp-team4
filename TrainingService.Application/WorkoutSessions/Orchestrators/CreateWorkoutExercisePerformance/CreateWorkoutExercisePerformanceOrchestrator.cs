using Ardalis.Result;
using MediatR;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Orchestrators.CreateWorkoutExercisePerformance;

public record CreateWorkoutExercisePerformanceOrchestrator(
    Guid SessionId,
    Guid WorkoutExerciseId,
    WorkoutExercisePerformanceStatus Status,
    int? CompletedSets,
    int? Reps,
    int? DurationSeconds,
    decimal? WeightKg,
    decimal? DistanceMeters
) : IRequest<Result<Guid>>;