using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Domain.WorkoutSessions;

namespace TrainingService.Application.WorkoutSessions.Queries.GetWorkoutSessionWorkoutId;

public class GetWorkoutSessionWorkoutIdQueryHandler
    : IRequestHandler<GetWorkoutSessionWorkoutIdQuery, Guid?>
{
    private readonly IGenericRepository<WorkoutSession> _repository;
    private readonly ICurrentUser _currentUser;

    public GetWorkoutSessionWorkoutIdQueryHandler(
        IGenericRepository<WorkoutSession> repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<Guid?> Handle(
        GetWorkoutSessionWorkoutIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.Get(x =>
                x.Id == request.SessionId &&
                !x.IsDeleted &&
                x.UserTrainingProgram.UserId == _currentUser.UserId)
            .Select(x => (Guid?)x.ProgramWorkout.WorkoutId)
            .FirstOrDefaultAsync(cancellationToken);
    }
}