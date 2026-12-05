using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Domain.WorkoutSessions;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Commands.CancelWorkoutSession;

public class CancelWorkoutSessionCommandHandler
    : IRequestHandler<CancelWorkoutSessionCommand, Result>
{
    private readonly IGenericRepository<WorkoutSession> _repository;
    private readonly IWorkoutSessionLock _sessionLock;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public CancelWorkoutSessionCommandHandler(
        IGenericRepository<WorkoutSession> repository,
        IWorkoutSessionLock sessionLock,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _sessionLock = sessionLock;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(
        CancelWorkoutSessionCommand request,
        CancellationToken cancellationToken)
    {
        Result result = Result.Success();

        await _unitOfWork.ExecuteAsync(async ct =>
        {
            var session = await _sessionLock.GetForUpdateAsync(
                request.SessionId,
                ct);

            if (session is null)
            {
                result = Result.NotFound("Workout session not found.");
                return;
            }

            var belongsToUser = await _repository.Get(x =>
                    x.Id == request.SessionId &&
                    !x.IsDeleted &&
                    x.UserTrainingProgram.UserId == _currentUser.UserId)
                .AnyAsync(ct);

            if (!belongsToUser)
            {
                result = Result.NotFound("Workout session not found.");
                return;
            }

            if (session.Status != WorkoutSessionStatus.InProgress)
            {
                result = Result.Conflict(
                    "Only in-progress workout sessions can be canceled.");
                return;
            }

            session.Status = WorkoutSessionStatus.Canceled;
            session.FinishedAt = DateTime.UtcNow;

            result = Result.Success();

        }, cancellationToken);

        return result;
    }
}