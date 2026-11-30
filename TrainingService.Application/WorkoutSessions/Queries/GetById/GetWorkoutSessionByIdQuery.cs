using MediatR;
using TrainingService.Application.WorkoutSessions.Dtos;

namespace TrainingService.Application.WorkoutSessions.Queries.GetById;

public record GetWorkoutSessionByIdQuery(Guid Id)
    : IRequest<WorkoutSessionDto?>;