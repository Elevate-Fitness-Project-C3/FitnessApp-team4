using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.WorkoutSessions.Dtos;

namespace TrainingService.Application.WorkoutSessions.Queries.GetById;

public class GetWorkoutSessionByIdQueryHandler
    : IRequestHandler<GetWorkoutSessionByIdQuery, WorkoutSessionDto?>
{
    private readonly IGenericRepository<Domain.WorkoutSessions.WorkoutSession> _repository;
    private readonly ICurrentUser _currentUser;

    public GetWorkoutSessionByIdQueryHandler(
        IGenericRepository<Domain.WorkoutSessions.WorkoutSession> repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<WorkoutSessionDto?> Handle(
        GetWorkoutSessionByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.Get(x =>
                x.Id == request.Id &&
                !x.IsDeleted &&
                x.UserTrainingProgram.UserId == _currentUser.UserId)
            .AsNoTracking()
            .Select(x => new WorkoutSessionDto(
                x.Id,
                x.UserTrainingProgramId,
                x.ProgramWorkoutId,
                x.StartedAt,
                x.FinishedAt,
                x.Status
            ))
            .FirstOrDefaultAsync(cancellationToken);
    }
}