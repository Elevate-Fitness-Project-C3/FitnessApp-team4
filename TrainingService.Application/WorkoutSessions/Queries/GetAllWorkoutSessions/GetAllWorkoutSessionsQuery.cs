using MediatR;
using TrainingService.Application.WorkoutSessions.Dtos;

namespace TrainingService.Application.WorkoutSessions.Queries.GetAllWorkoutSessions;

public record GetAllWorkoutSessionsQuery
    : IRequest<List<WorkoutSessionDto>>;