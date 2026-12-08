using Ardalis.Result;
using MediatR;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.ProgramWorkouts.Queries.GetProgramWorkoutById;
using TrainingService.Application.UserTrainingProgram.Queries.GetActiveUserTrainingProgram;
using TrainingService.Application.WorkoutSessions.Commands.CreateWorkoutSession;
using TrainingService.Application.WorkoutSessions.Queries.GetInProgressWorkoutSession;

namespace TrainingService.Application.WorkoutSessions.Orchestrators.StartWorkoutSession;

public class StartWorkoutSessionOrchestratorHandler
    : IRequestHandler<StartWorkoutSessionOrchestrator, Result<Guid>>
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IProgramLifecycleLock _lifecycleLock;

    public StartWorkoutSessionOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork,
        ICurrentUser currentUser, IProgramLifecycleLock lifecycleLock)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _lifecycleLock = lifecycleLock;
    }

    public async Task<Result<Guid>> Handle(
        StartWorkoutSessionOrchestrator request,
        CancellationToken cancellationToken)
    {
        Result<Guid> result = Result<Guid>.Conflict("Another training lifecycle operation is in progress.");
        await _unitOfWork.ExecuteAsync(async ct =>
        {
            if (await _lifecycleLock.TryAcquireAsync(_currentUser.UserId, ct))
                result = await StartUnderLockAsync(request, ct);
        }, cancellationToken);

        return result;
    }

    private async Task<Result<Guid>> StartUnderLockAsync(StartWorkoutSessionOrchestrator request,
        CancellationToken cancellationToken)
    {
        var activeProgram = await _mediator.Send(
            new GetActiveUserTrainingProgramQuery(),
            cancellationToken);

        if (activeProgram is null)
            return Result<Guid>.NotFound("No active training program found.");

        var programWorkoutResult = await _mediator.Send(
            new GetProgramWorkoutByIdQuery(
                request.ProgramWorkoutId,
                activeProgram.ProgramId),
            cancellationToken);

        if (!programWorkoutResult.IsSuccess || programWorkoutResult.Value is null)
            return Result<Guid>.NotFound(
                "The workout does not belong to the active training program.");

        var validProgramWorkoutId = programWorkoutResult.Value.Value;

        var existingSessionResult = await _mediator.Send(
            new GetInProgressWorkoutSessionQuery(activeProgram.Id),
            cancellationToken);

        if (existingSessionResult.IsSuccess &&
            existingSessionResult.Value is not null)
        {
            var existingSession = existingSessionResult.Value;

            if (existingSession.ProgramWorkoutId == validProgramWorkoutId)
                return Result<Guid>.Success(existingSession.Id);

            return Result<Guid>.Conflict(
                "Another workout session is already in progress.");
        }

        return await _mediator.Send(
            new CreateWorkoutSessionCommand(
                activeProgram.Id,
                validProgramWorkoutId),
            cancellationToken);
    }
}