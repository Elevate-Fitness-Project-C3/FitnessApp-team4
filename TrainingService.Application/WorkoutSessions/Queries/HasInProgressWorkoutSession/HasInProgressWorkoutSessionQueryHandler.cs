using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Domain.WorkoutSessions;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Queries.HasInProgressWorkoutSession;

public class HasInProgressWorkoutSessionQueryHandler
    : IRequestHandler<HasInProgressWorkoutSessionQuery, bool>
{
    private readonly IGenericRepository<WorkoutSession> _repository;
    private readonly ICurrentUser _currentUser;

    public HasInProgressWorkoutSessionQueryHandler(
        IGenericRepository<WorkoutSession> repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<bool> Handle(
        HasInProgressWorkoutSessionQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.Get(x =>
                x.UserTrainingProgram.UserId == _currentUser.UserId &&
                x.Status == WorkoutSessionStatus.InProgress &&
                !x.IsDeleted)
            .AnyAsync(cancellationToken);
    }
}