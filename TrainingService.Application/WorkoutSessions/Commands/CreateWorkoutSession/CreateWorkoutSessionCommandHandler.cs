using Ardalis.Result;
using MediatR;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Domain.WorkoutSessions;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Commands.CreateWorkoutSession;

public class CreateWorkoutSessionCommandHandler
    : IRequestHandler<CreateWorkoutSessionCommand, Result<Guid>>
{
    private readonly IGenericRepository<WorkoutSession> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateWorkoutSessionCommandHandler(
        IGenericRepository<WorkoutSession> repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        CreateWorkoutSessionCommand request,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var session = new WorkoutSession
        {
            Id = Guid.NewGuid(),
            UserTrainingProgramId = request.UserTrainingProgramId,
            ProgramWorkoutId = request.ProgramWorkoutId,
            StartedAt = now,
            CreatedAt = now,
            Status = WorkoutSessionStatus.InProgress
        };

        await _repository.AddAsync(session);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Created(session.Id);
    }
}