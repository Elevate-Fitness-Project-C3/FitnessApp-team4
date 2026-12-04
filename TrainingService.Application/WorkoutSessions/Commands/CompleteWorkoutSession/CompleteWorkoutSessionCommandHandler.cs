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
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public CompleteWorkoutSessionCommandHandler(
        IGenericRepository<WorkoutSession> repository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(
        CompleteWorkoutSessionCommand request,
        CancellationToken cancellationToken)
    {
        if (!request.ConfirmFinish)
            return Result.Invalid(
                new ValidationError("Finish confirmation is required."));

        var session = await _repository.Get(x =>
                x.Id == request.SessionId &&
                !x.IsDeleted &&
                x.UserTrainingProgram.UserId == _currentUser.UserId)
            .Include(x => x.ExercisePerformances)
            .FirstOrDefaultAsync(cancellationToken);

        if (session is null)
            return Result.NotFound("Workout session not found.");

        if (session.Status != WorkoutSessionStatus.InProgress)
            return Result.Conflict(
                "Only in-progress workout sessions can be completed.");

        var hasPerformedExercise = session.ExercisePerformances
            .Any(x =>
                !x.IsDeleted &&
                x.Status == WorkoutExercisePerformanceStatus.Performed);

        if (!hasPerformedExercise)
            return Result.Invalid(
                new ValidationError(
                    "At least one exercise must be performed before completing the session."));

        session.Status = WorkoutSessionStatus.Completed;
        session.FinishedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}