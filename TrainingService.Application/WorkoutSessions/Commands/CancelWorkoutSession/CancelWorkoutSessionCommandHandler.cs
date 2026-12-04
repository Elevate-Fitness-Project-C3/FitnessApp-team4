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
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public CancelWorkoutSessionCommandHandler(
        IGenericRepository<WorkoutSession> repository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(
        CancelWorkoutSessionCommand request,
        CancellationToken cancellationToken)
    {
        var session = await _repository.Get(x =>
                x.Id == request.SessionId &&
                !x.IsDeleted &&
                x.UserTrainingProgram.UserId == _currentUser.UserId)
            .FirstOrDefaultAsync(cancellationToken);

        if (session is null)
            return Result.NotFound("Workout session not found.");

        if (session.Status != WorkoutSessionStatus.InProgress)
            return Result.Conflict(
                "Only in-progress workout sessions can be canceled.");

        session.Status = WorkoutSessionStatus.Canceled;
        session.FinishedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}