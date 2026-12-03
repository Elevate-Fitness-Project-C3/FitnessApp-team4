using Ardalis.Result;
using MediatR;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Commands.CreateWorkoutExercisePerformance;
public record CreateWorkoutExercisePerformanceCommand(
    Guid SessionId,
    Guid WorkoutExerciseId,
    WorkoutExercisePerformanceStatus Status,
    int? CompletedSets,
    int? Reps,
    int? DurationSeconds,
    decimal? WeightKg,
    decimal? DistanceMeters
) : IRequest<Result<Guid>>;