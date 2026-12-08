using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.WorkoutSessions.Queries.HasInProgressWorkoutSession;
using TrainingService.Domain.UserTrainingPrograms.Enums;

namespace TrainingService.Application.UserTrainingProgram.Commands.StopUserTrainingProgram;

public class StopUserTrainingProgramCommandHandler
    : IRequestHandler<StopUserTrainingProgramCommand, Result>
{
    private readonly IGenericRepository<Domain.UserTrainingPrograms.UserTrainingProgram> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IMediator _mediator;
    private readonly IProgramLifecycleLock _lifecycleLock;

    public StopUserTrainingProgramCommandHandler(
        IGenericRepository<Domain.UserTrainingPrograms.UserTrainingProgram> repository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IMediator mediator,
        IProgramLifecycleLock lifecycleLock)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _mediator = mediator;
        _lifecycleLock = lifecycleLock;
    }

    public async Task<Result> Handle(
        StopUserTrainingProgramCommand request,
        CancellationToken cancellationToken)
    {
        Result result = Result.Conflict("Another training lifecycle operation is in progress.");
        await _unitOfWork.ExecuteAsync(async ct =>
        {
            if (await _lifecycleLock.TryAcquireAsync(_currentUser.UserId, ct))
                result = await StopUnderLockAsync(ct);
        }, cancellationToken);
        return result;
    }

    private async Task<Result> StopUnderLockAsync(CancellationToken cancellationToken)
    {
        var hasInProgressSession = await _mediator.Send(
            new HasInProgressWorkoutSessionQuery(),
            cancellationToken);

        if (hasInProgressSession)
            return Result.Conflict(
                "You cannot stop your program while a workout session is in progress. Complete or cancel it first.");
        
        var userId = _currentUser.UserId;

        var activeProgram = await _repository
            .Get(x =>
                x.UserId == userId &&
                x.Status == UserTrainingProgramStatus.Active &&
                !x.IsDeleted)
            .FirstOrDefaultAsync(cancellationToken);

        if (activeProgram is null)
            return Result.NotFound("No active training program found.");

        activeProgram.Status = UserTrainingProgramStatus.Stopped;
        activeProgram.StoppedAt = DateTime.UtcNow;
        activeProgram.UpdatedAt = DateTime.UtcNow;

        _repository.Update(activeProgram);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}