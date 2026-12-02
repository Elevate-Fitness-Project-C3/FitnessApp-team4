using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.WorkoutSessions.Dtos;
using TrainingService.Domain.WorkoutSessions.Enums;

namespace TrainingService.Application.WorkoutSessions.Queries.GetInProgressWorkoutSession;

public class GetInProgressWorkoutSessionQueryHandler
    : IRequestHandler<GetInProgressWorkoutSessionQuery, Result<WorkoutSessionDto?>>
{
    private readonly IGenericRepository<Domain.WorkoutSessions.WorkoutSession> _repository;

    public GetInProgressWorkoutSessionQueryHandler(
        IGenericRepository<Domain.WorkoutSessions.WorkoutSession> repository)
    {
        _repository = repository;
    }

    public async Task<Result<WorkoutSessionDto?>> Handle(
        GetInProgressWorkoutSessionQuery request,
        CancellationToken cancellationToken)
    {
        var session = await _repository.Get(x =>
                x.UserTrainingProgramId == request.UserTrainingProgramId &&
                x.Status == WorkoutSessionStatus.InProgress &&
                !x.IsDeleted)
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

        if (session is null)
            return Result<WorkoutSessionDto?>.NotFound();

        return Result<WorkoutSessionDto?>.Success(session);
    }
}