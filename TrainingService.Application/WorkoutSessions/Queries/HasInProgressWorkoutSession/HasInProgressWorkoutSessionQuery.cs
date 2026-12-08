using MediatR;

namespace TrainingService.Application.WorkoutSessions.Queries.HasInProgressWorkoutSession;

public record HasInProgressWorkoutSessionQuery : IRequest<bool>;