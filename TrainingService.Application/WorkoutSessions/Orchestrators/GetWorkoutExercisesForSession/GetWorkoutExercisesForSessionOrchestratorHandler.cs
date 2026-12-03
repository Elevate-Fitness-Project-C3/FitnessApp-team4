using MediatR;
using TrainingService.Application.WorkoutSessions.Dtos;
using TrainingService.Application.WorkoutSessions.Queries.GetWorkoutExercisesForSession;
using TrainingService.Application.WorkoutSessions.Queries.GetWorkoutSessionWorkoutId;

namespace TrainingService.Application.WorkoutSessions.Orchestrators.GetWorkoutExercisesForSession;

public class GetWorkoutExercisesForSessionOrchestratorHandler
    : IRequestHandler<
        GetWorkoutExercisesForSessionOrchestrator,
        List<WorkoutExercisePerformanceDto>?>
{
    private readonly IMediator _mediator;

    public GetWorkoutExercisesForSessionOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<List<WorkoutExercisePerformanceDto>?> Handle(
        GetWorkoutExercisesForSessionOrchestrator request,
        CancellationToken cancellationToken)
    {
        var workoutId = await _mediator.Send(
            new GetWorkoutSessionWorkoutIdQuery(request.SessionId),
            cancellationToken);

        if (workoutId is null)
            return null;

        return await _mediator.Send(
            new GetWorkoutExercisesForSessionQuery(
                request.SessionId,
                workoutId.Value),
            cancellationToken);
    }
}