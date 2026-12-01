using MediatR;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.WorkoutSessions.Dtos;

namespace TrainingService.Application.WorkoutSessions.Queries.GetById;

public class GetWorkoutSessionByIdQueryHandler
    : IRequestHandler<GetWorkoutSessionByIdQuery, WorkoutSessionDto?>
{
    private readonly IGenericRepository<Domain.WorkoutSessions.WorkoutSession> _repository;

    public GetWorkoutSessionByIdQueryHandler(
        IGenericRepository<Domain.WorkoutSessions.WorkoutSession> repository)
    {
        _repository = repository;
    }

    public Task<WorkoutSessionDto?> Handle(
        GetWorkoutSessionByIdQuery request,
        CancellationToken cancellationToken)
    {
        var session = _repository.Get(x =>
                x.Id == request.Id &&
                !x.IsDeleted)
            .FirstOrDefault();

        if (session is null)
            return Task.FromResult<WorkoutSessionDto?>(null);

        var response = new WorkoutSessionDto(
            session.Id,
            session.UserTrainingProgramId,
            session.ProgramWorkoutId,
            session.StartedAt,
            session.FinishedAt,
            session.Status
        );

        return Task.FromResult<WorkoutSessionDto?>(response);
    }
}