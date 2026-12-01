using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Dtos;

public record WorkoutSessionDto(
    Guid Id,
    Guid UserTrainingProgramId,
    Guid ProgramWorkoutId,
    DateTime StartedAt,
    DateTime? FinishedAt,
    WorkoutSessionStatus Status
);