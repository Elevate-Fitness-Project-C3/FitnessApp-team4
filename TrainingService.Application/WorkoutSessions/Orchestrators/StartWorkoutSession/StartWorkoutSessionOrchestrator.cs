using Ardalis.Result;
using MediatR;

namespace TrainingService.Application.WorkoutSessions.Orchestrators.StartWorkoutSession;

public record StartWorkoutSessionOrchestrator(Guid ProgramWorkoutId)
    : IRequest<Result<Guid>>;