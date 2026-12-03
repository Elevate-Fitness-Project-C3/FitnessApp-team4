using MediatR;

namespace TrainingService.Application.WorkoutSessions.Queries.GetWorkoutSessionWorkoutId;

public record GetWorkoutSessionWorkoutIdQuery(Guid SessionId)
    : IRequest<Guid?>;