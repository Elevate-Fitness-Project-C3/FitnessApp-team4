using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.WorkoutSessions.Dtos;

namespace TrainingService.Application.WorkoutSessions.Queries.GetWorkoutSessionForPerformance;

public class GetWorkoutSessionForPerformanceQueryHandler
    : IRequestHandler<GetWorkoutSessionForPerformanceQuery, WorkoutSessionForPerformanceDto?>
{
    private readonly IGenericRepository<Domain.WorkoutSessions.WorkoutSession> _repository;
    private readonly ICurrentUser _currentUser;

    public GetWorkoutSessionForPerformanceQueryHandler(
        IGenericRepository<Domain.WorkoutSessions.WorkoutSession> repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<WorkoutSessionForPerformanceDto?> Handle(
        GetWorkoutSessionForPerformanceQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.Get(x =>
                x.Id == request.SessionId &&
                !x.IsDeleted &&
                x.UserTrainingProgram.UserId == _currentUser.UserId)
            .AsNoTracking()
            .Select(x => new WorkoutSessionForPerformanceDto(
                x.Id,
                x.ProgramWorkout.WorkoutId,
                x.Status))
            .FirstOrDefaultAsync(cancellationToken);
    }
}