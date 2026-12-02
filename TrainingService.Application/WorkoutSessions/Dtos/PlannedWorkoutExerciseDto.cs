namespace TrainingService.Application.WorkoutSessions.Dtos;

public record PlannedWorkoutExerciseDto(
    int? Sets,
    int? Reps,
    int? DurationSeconds
);