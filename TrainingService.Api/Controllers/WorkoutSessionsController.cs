using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Api.Common.Mapping;
using TrainingService.Application.WorkoutSessions.Commands.CancelWorkoutSession;
using TrainingService.Application.WorkoutSessions.Commands.CompleteWorkoutSession;
using TrainingService.Application.WorkoutSessions.Commands.CreateWorkoutExercisePerformance;
using TrainingService.Application.WorkoutSessions.Orchestrators.CreateWorkoutExercisePerformance;
using TrainingService.Application.WorkoutSessions.Orchestrators.GetWorkoutExercisesForSession;
using TrainingService.Application.WorkoutSessions.Orchestrators.StartWorkoutSession;
using TrainingService.Application.WorkoutSessions.Queries.GetAllWorkoutSessions;
using TrainingService.Application.WorkoutSessions.Queries.GetById;
using TrainingService.Application.WorkoutSessions.Queries.GetWorkoutExercisesForSession;

namespace TrainingService.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/workout-sessions")]
public class WorkoutSessionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public WorkoutSessionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("start")]
    public async Task<IResult> Start(
        [FromBody] StartWorkoutSessionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new StartWorkoutSessionOrchestrator(request.ProgramWorkoutId),
            cancellationToken);

        return result.ToApiResponse();
    }
    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var session = await _mediator.Send(
            new GetWorkoutSessionByIdQuery(id),
            cancellationToken);

        if (session is null)
            return NotFound();

        return Ok(session);
    }
    
    [HttpPost("{sessionId:guid}/performances")]
    public async Task<IResult> CreatePerformance(
        Guid sessionId,
        [FromBody] CreateWorkoutExercisePerformanceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CreateWorkoutExercisePerformanceOrchestrator(
                sessionId,
                request.WorkoutExerciseId,
                request.Status,
                request.CompletedSets,
                request.Reps,
                request.DurationSeconds,
                request.WeightKg,
                request.DistanceMeters),
            cancellationToken);

        return result.ToApiResponse();
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var sessions = await _mediator.Send(
            new GetAllWorkoutSessionsQuery(),
            cancellationToken);

        return Ok(sessions);
    }
    
    [HttpPost("{sessionId:guid}/complete")]
    public async Task<IResult> Complete(
        Guid sessionId,
        [FromBody] CompleteWorkoutSessionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CompleteWorkoutSessionCommand(
                sessionId,
                request.ConfirmFinish),
            cancellationToken);

        return result.ToApiResponse();
    }
    
    [HttpPost("{sessionId:guid}/cancel")]
    public async Task<IResult> Cancel(
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CancelWorkoutSessionCommand(sessionId),
            cancellationToken);

        return result.ToApiResponse();
    }
    
    [HttpGet("{sessionId:guid}/exercises")]
    public async Task<IActionResult> GetExercises(
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var exercises = await _mediator.Send(
            new GetWorkoutExercisesForSessionOrchestrator(sessionId),
            cancellationToken);

        if (exercises is null)
            return NotFound();

        return Ok(exercises);
    }
}