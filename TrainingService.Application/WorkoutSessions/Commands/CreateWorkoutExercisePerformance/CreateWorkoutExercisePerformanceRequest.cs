using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Commands.CreateWorkoutExercisePerformance;

public record CreateWorkoutExercisePerformanceRequest(
    Guid WorkoutExerciseId,
    WorkoutExercisePerformanceStatus Status,
    int? CompletedSets,
    int? Reps,
    int? DurationSeconds,
    decimal? WeightKg,
    decimal? DistanceMeters
);