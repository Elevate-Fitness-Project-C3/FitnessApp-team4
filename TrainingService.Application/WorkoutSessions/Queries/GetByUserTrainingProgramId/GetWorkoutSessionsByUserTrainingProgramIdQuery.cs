using MediatR;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Queries.GetByUserTrainingProgramId;

public sealed record WorkoutSessionSlotSummaryDto(
    Guid Id,
    Guid ProgramWorkoutId,
    WorkoutSessionStatus Status,
    DateTime StartedAt,
    DateTime? FinishedAt
);

public sealed record GetWorkoutSessionsByUserTrainingProgramIdQuery(Guid UserTrainingProgramId)
    : IRequest<IReadOnlyList<WorkoutSessionSlotSummaryDto>>;
