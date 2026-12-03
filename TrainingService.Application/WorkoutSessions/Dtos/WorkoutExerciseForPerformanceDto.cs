using TrainingService.Domain.Exercises.Enums;

namespace TrainingService.Application.WorkoutSessions.Dtos;

public record WorkoutExerciseForPerformanceDto(
    Guid Id,
    ExerciseTrackingType TrackingType
);