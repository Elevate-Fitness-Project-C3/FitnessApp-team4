using TrainingService.Domain.Exercises.Enums;

namespace TrainingService.Application.WorkoutSessions.Dtos;

public record WorkoutExercisePerformanceDto(
    Guid WorkoutExerciseId,
    string ExerciseName,
    ExerciseTrackingType TrackingType,
    string Status,
    PlannedWorkoutExerciseDto Planned,
    ActualWorkoutExerciseDto? Actual
);