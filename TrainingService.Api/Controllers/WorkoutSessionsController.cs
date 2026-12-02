using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Api.Common.Mapping;
using TrainingService.Application.WorkoutSessions.Commands.CreateWorkoutExercisePerformance;
using TrainingService.Application.WorkoutSessions.Orchestrators.CreateWorkoutExercisePerformance;
using TrainingService.Application.WorkoutSessions.Orchestrators.StartWorkoutSession;
using TrainingService.Application.WorkoutSessions.Queries.GetAllWorkoutSessions;
using TrainingService.Application.WorkoutSessions.Queries.GetById;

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
}