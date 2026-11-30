using Ardalis.Result;
using MediatR;

namespace TrainingService.Application.WorkoutSessions.Commands.CreateWorkoutSession;


public record CreateWorkoutSessionCommand(
    Guid UserTrainingProgramId,
    Guid ProgramWorkoutId
) : IRequest<Result<Guid>>;