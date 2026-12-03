using MediatR;
using TrainingService.Application.WorkoutSessions.Dtos;

namespace TrainingService.Application.WorkoutSessions.Orchestrators.GetWorkoutExercisesForSession;

public record GetWorkoutExercisesForSessionOrchestrator(Guid SessionId)
    : IRequest<List<WorkoutExercisePerformanceDto>?>;