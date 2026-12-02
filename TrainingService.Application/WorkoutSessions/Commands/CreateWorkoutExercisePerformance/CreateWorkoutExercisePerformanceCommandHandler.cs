using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Domain.WorkoutSessions;

namespace TrainingService.Application.WorkoutSessions.Commands.CreateWorkoutExercisePerformance;

public class CreateWorkoutExercisePerformanceCommandHandler
    : IRequestHandler<CreateWorkoutExercisePerformanceCommand, Result<Guid>>
{
    private readonly IGenericRepository<WorkoutExercisePerformance> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateWorkoutExercisePerformanceCommandHandler(
        IGenericRepository<WorkoutExercisePerformance> repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        CreateWorkoutExercisePerformanceCommand request,
        CancellationToken cancellationToken)
    {
        var alreadyRecorded = await _repository.Get(x =>
                x.WorkoutSessionId == request.SessionId &&
                x.WorkoutExerciseId == request.WorkoutExerciseId &&
                !x.IsDeleted)
            .AnyAsync(cancellationToken);

        if (alreadyRecorded)
            return Result<Guid>.Conflict(
                "Performance for this exercise has already been recorded.");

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

        await _repository.AddAsync(performance);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Created(performance.Id);
    }
}