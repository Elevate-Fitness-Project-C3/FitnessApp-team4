using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Domain.WorkoutSessions;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Commands.CompleteWorkoutSession;

public class CompleteWorkoutSessionCommandHandler
    : IRequestHandler<CompleteWorkoutSessionCommand, Result>
{
    private readonly IGenericRepository<WorkoutSession> _repository;
    private readonly IGenericRepository<WorkoutExercisePerformance> _performanceRepository;
    private readonly IWorkoutSessionLock _sessionLock;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public CompleteWorkoutSessionCommandHandler(
        IGenericRepository<WorkoutSession> repository,
        IGenericRepository<WorkoutExercisePerformance> performanceRepository,
        IWorkoutSessionLock sessionLock,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _performanceRepository = performanceRepository;
        _sessionLock = sessionLock;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(
        CompleteWorkoutSessionCommand request,
        CancellationToken cancellationToken)
    {
        if (!request.ConfirmFinish)
        {
            return Result.Invalid(
                new ValidationError("Finish confirmation is required."));
        }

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
                    "Only in-progress workout sessions can be completed.");
                return;
            }

            var hasPerformedExercise = await _performanceRepository.Get(x =>
                    x.WorkoutSessionId == request.SessionId &&
                    !x.IsDeleted &&
                    x.Status == WorkoutExercisePerformanceStatus.Performed)
                .AnyAsync(ct);

            if (!hasPerformedExercise)
            {
                result = Result.Invalid(
                    new ValidationError(
                        "At least one exercise must be performed before completing the session."));
                return;
            }

            session.Status = WorkoutSessionStatus.Completed;
            session.FinishedAt = DateTime.UtcNow;

            result = Result.Success();

        }, cancellationToken);

        return result;
    }
}