using MediatR;
using TrainingService.Application.WorkoutSessions.Dtos;

namespace TrainingService.Application.WorkoutSessions.Queries.GetWorkoutSessionForPerformance;

public record GetWorkoutSessionForPerformanceQuery(Guid SessionId)
    : IRequest<WorkoutSessionForPerformanceDto?>;