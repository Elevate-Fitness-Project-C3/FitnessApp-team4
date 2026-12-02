using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Domain.WorkoutSessions;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Commands.CreateWorkoutSession;

public class CreateWorkoutSessionCommandHandler
    : IRequestHandler<CreateWorkoutSessionCommand, Result<Guid>>
{
    private const string ActiveSessionIndex =
        "UX_WorkoutSessions_Active_UserTrainingProgram";

    private readonly IGenericRepository<WorkoutSession> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUniqueConstraintViolationDetector _violationDetector;

    public CreateWorkoutSessionCommandHandler(
        IGenericRepository<WorkoutSession> repository,
        IUnitOfWork unitOfWork,
        IUniqueConstraintViolationDetector violationDetector)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _violationDetector = violationDetector;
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

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Created(session.Id);
        }
        catch (DbUpdateException ex)
            when (_violationDetector.IsViolation(ex, ActiveSessionIndex))
        {
            _unitOfWork.Detach(session);

            var existingSession = await _repository.Get(x =>
                    x.UserTrainingProgramId == request.UserTrainingProgramId &&
                    x.Status == WorkoutSessionStatus.InProgress &&
                    !x.IsDeleted)
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            if (existingSession is null)
                throw;

            if (existingSession.ProgramWorkoutId == request.ProgramWorkoutId)
                return Result<Guid>.Success(existingSession.Id);

            return Result<Guid>.Conflict(
                "Another workout session is already in progress.");
        }
    }
}