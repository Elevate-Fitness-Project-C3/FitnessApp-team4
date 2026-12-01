using Ardalis.Result;
using MediatR;
using TrainingService.Application.WorkoutSessions.Dtos;

namespace TrainingService.Application.WorkoutSessions.Queries.GetInProgressWorkoutSession;


public record GetInProgressWorkoutSessionQuery(Guid UserTrainingProgramId)
    : IRequest<Result<WorkoutSessionDto?>>;