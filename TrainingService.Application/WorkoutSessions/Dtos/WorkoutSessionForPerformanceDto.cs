using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Dtos;

public record WorkoutSessionForPerformanceDto(
    Guid Id,
    Guid WorkoutId,
    WorkoutSessionStatus Status
);