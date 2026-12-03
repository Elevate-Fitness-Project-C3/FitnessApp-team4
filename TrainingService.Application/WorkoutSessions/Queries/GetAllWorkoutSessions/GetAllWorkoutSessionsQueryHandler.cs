using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.WorkoutSessions.Dtos;
using TrainingService.Domain.WorkoutSessions;

namespace TrainingService.Application.WorkoutSessions.Queries.GetAllWorkoutSessions;

public class GetAllWorkoutSessionsQueryHandler
    : IRequestHandler<GetAllWorkoutSessionsQuery, List<WorkoutSessionDto>>
{
    private readonly IGenericRepository<WorkoutSession> _repository;
    private readonly ICurrentUser _currentUser;

    public GetAllWorkoutSessionsQueryHandler(
        IGenericRepository<WorkoutSession> repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<List<WorkoutSessionDto>> Handle(
        GetAllWorkoutSessionsQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.Get(x =>
                !x.IsDeleted &&
                x.UserTrainingProgram.UserId == _currentUser.UserId)
            .AsNoTracking()
            .OrderByDescending(x => x.StartedAt)
            .Select(x => new WorkoutSessionDto(
                x.Id,
                x.UserTrainingProgramId,
                x.ProgramWorkoutId,
                x.StartedAt,
                x.FinishedAt,
                x.Status))
            .ToListAsync(cancellationToken);
    }
}