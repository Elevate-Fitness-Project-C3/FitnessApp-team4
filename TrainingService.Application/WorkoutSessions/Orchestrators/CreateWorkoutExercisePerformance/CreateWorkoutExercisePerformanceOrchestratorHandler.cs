using Ardalis.Result;
using MediatR;
using TrainingService.Application.WorkoutSessions.Commands.CreateWorkoutExercisePerformance;
using TrainingService.Application.WorkoutSessions.Queries.GetWorkoutExerciseForPerformance;
using TrainingService.Application.WorkoutSessions.Queries.GetWorkoutSessionForPerformance;
using TrainingService.Domain.Exercises.Enums;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Orchestrators.CreateWorkoutExercisePerformance;

public class CreateWorkoutExercisePerformanceOrchestratorHandler
    : IRequestHandler<CreateWorkoutExercisePerformanceOrchestrator, Result<Guid>>
{
    private readonly IMediator _mediator;

    public CreateWorkoutExercisePerformanceOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<Result<Guid>> Handle(
        CreateWorkoutExercisePerformanceOrchestrator request,
        CancellationToken cancellationToken)
    {
        var session = await _mediator.Send(
            new GetWorkoutSessionForPerformanceQuery(request.SessionId),
            cancellationToken);

        if (session is null)
            return Result<Guid>.NotFound("Workout session not found.");

        if (session.Status != WorkoutSessionStatus.InProgress)
            return Result<Guid>.Conflict(
                "Cannot add performance to a finished workout session.");

        var workoutExercise = await _mediator.Send(
            new GetWorkoutExerciseForPerformanceQuery(
                request.WorkoutExerciseId,
                session.WorkoutId),
            cancellationToken);

        if (workoutExercise is null)
            return Result<Guid>.NotFound(
                "The exercise does not belong to this workout session.");
        
        if (!IsValidPerformance(workoutExercise.TrackingType, request))
            return Result<Guid>.Invalid(
                new ValidationError(
                    "Performance metrics do not match the exercise tracking type."));

        return await _mediator.Send(
            new CreateWorkoutExercisePerformanceCommand(
                request.SessionId,
                request.WorkoutExerciseId,
                request.Status,
                request.CompletedSets,
                request.Reps,
                request.DurationSeconds,
                request.WeightKg,
                request.DistanceMeters),
            cancellationToken);
    }

    private static bool IsValidPerformance(
        ExerciseTrackingType trackingType,
        CreateWorkoutExercisePerformanceOrchestrator request)
    {
        if (request.Status == WorkoutExercisePerformanceStatus.Skipped)
        {
            return request.CompletedSets is null &&
                   request.Reps is null &&
                   request.DurationSeconds is null &&
                   request.WeightKg is null &&
                   request.DistanceMeters is null;
        }

        return trackingType switch
        {
            ExerciseTrackingType.Reps =>
                request.CompletedSets.HasValue &&
                request.Reps.HasValue &&
                request.DurationSeconds is null &&
                request.DistanceMeters is null,

            ExerciseTrackingType.Duration =>
                request.DurationSeconds.HasValue &&
                request.CompletedSets is null &&
                request.Reps is null &&
                request.WeightKg is null &&
                request.DistanceMeters is null,

            ExerciseTrackingType.Distance =>
                request.DistanceMeters.HasValue &&
                request.CompletedSets is null &&
                request.Reps is null &&
                request.DurationSeconds is null &&
                request.WeightKg is null,

            _ => false
        };
    }
}