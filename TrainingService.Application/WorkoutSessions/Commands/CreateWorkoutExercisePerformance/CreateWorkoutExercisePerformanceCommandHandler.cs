using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Domain.WorkoutSessions;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Commands.CreateWorkoutExercisePerformance;

public class CreateWorkoutExercisePerformanceCommandHandler
    : IRequestHandler<CreateWorkoutExercisePerformanceCommand, Result<Guid>>
{
    private readonly IGenericRepository<WorkoutSession> _sessionRepository;
    private readonly IGenericRepository<WorkoutExercisePerformance> _performanceRepository;
    private readonly IWorkoutSessionLock _sessionLock;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public CreateWorkoutExercisePerformanceCommandHandler(
        IGenericRepository<WorkoutSession> sessionRepository,
        IGenericRepository<WorkoutExercisePerformance> performanceRepository,
        IWorkoutSessionLock sessionLock,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _sessionRepository = sessionRepository;
        _performanceRepository = performanceRepository;
        _sessionLock = sessionLock;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(
        CreateWorkoutExercisePerformanceCommand request,
        CancellationToken cancellationToken)
    {
        Result<Guid> result = Result<Guid>.Success(Guid.Empty);

        await _unitOfWork.ExecuteAsync(async ct =>
        {
            var session = await _sessionLock.GetForUpdateAsync(
                request.SessionId,
                ct);

            if (session is null)
            {
                result = Result<Guid>.NotFound(
                    "Workout session not found.");
                return;
            }

            var belongsToUser = await _sessionRepository.Get(x =>
                    x.Id == request.SessionId &&
                    !x.IsDeleted &&
                    x.UserTrainingProgram.UserId == _currentUser.UserId)
                .AnyAsync(ct);

            if (!belongsToUser)
            {
                result = Result<Guid>.NotFound(
                    "Workout session not found.");
                return;
            }

            if (session.Status != WorkoutSessionStatus.InProgress)
            {
                result = Result<Guid>.Conflict(
                    "Cannot add performance to a finished workout session.");
                return;
            }

            var alreadyRecorded = await _performanceRepository.Get(x =>
                    x.WorkoutSessionId == request.SessionId &&
                    x.WorkoutExerciseId == request.WorkoutExerciseId &&
                    !x.IsDeleted)
                .AnyAsync(ct);

            if (alreadyRecorded)
            {
                result = Result<Guid>.Conflict(
                    "Performance for this exercise has already been recorded.");
                return;
            }

            var now = DateTime.UtcNow;

            var performance = new WorkoutExercisePerformance
            {
                Id = Guid.NewGuid(),
                WorkoutSessionId = request.SessionId,
                WorkoutExerciseId = request.WorkoutExerciseId,
                Status = request.Status,
                CompletedSets = request.CompletedSets,
                Reps = request.Reps,
                DurationSeconds = request.DurationSeconds,
                WeightKg = request.WeightKg,
                DistanceMeters = request.DistanceMeters,
                CreatedAt = now
            };

            await _performanceRepository.AddAsync(performance);

            result = Result<Guid>.Created(performance.Id);

        }, cancellationToken);

        return result;
    }
}