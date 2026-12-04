using Ardalis.Result;
using MediatR;

namespace TrainingService.Application.WorkoutSessions.Commands.CancelWorkoutSession;

public record CancelWorkoutSessionCommand(Guid SessionId)
    : IRequest<Result>;