using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Domain.WorkoutSessions;

namespace TrainingService.Application.WorkoutSessions.Queries.GetByUserTrainingProgramId;

public sealed class GetWorkoutSessionsByUserTrainingProgramIdQueryHandler
    : IRequestHandler<GetWorkoutSessionsByUserTrainingProgramIdQuery, IReadOnlyList<WorkoutSessionSlotSummaryDto>>
{
    private readonly IGenericRepository<WorkoutSession> _repository;

    public GetWorkoutSessionsByUserTrainingProgramIdQueryHandler(
        IGenericRepository<WorkoutSession> repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<WorkoutSessionSlotSummaryDto>> Handle(
        GetWorkoutSessionsByUserTrainingProgramIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository
            .Get(ws =>
                ws.UserTrainingProgramId == request.UserTrainingProgramId &&
                !ws.IsDeleted)
            .AsNoTracking()
            .Select(ws => new WorkoutSessionSlotSummaryDto(
                ws.Id,
                ws.ProgramWorkoutId,
                ws.Status,
                ws.StartedAt,
                ws.FinishedAt
            ))
            .ToListAsync(cancellationToken);
    }
}
