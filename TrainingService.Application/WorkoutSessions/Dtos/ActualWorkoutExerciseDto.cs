namespace TrainingService.Application.WorkoutSessions.Dtos;

public record ActualWorkoutExerciseDto(
    int? CompletedSets,
    int? Reps,
    int? DurationSeconds,
    decimal? WeightKg,
    decimal? DistanceMeters
);