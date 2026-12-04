using Ardalis.Result;
using MediatR;

namespace TrainingService.Application.WorkoutSessions.Commands.CompleteWorkoutSession;

public record CompleteWorkoutSessionCommand(
    Guid SessionId,
    bool ConfirmFinish
) : IRequest<Result>;