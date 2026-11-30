using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.Programs.Dtos;

namespace TrainingService.Application.ProgramWorkouts.Queries.GetProgramWorkoutById;

public class GetProgramWorkoutByIdQueryHandler
    : IRequestHandler<GetProgramWorkoutByIdQuery, Result<Guid?>>
{
    private readonly IGenericRepository<Domain.Programs.ProgramWorkout> _repository;

    public GetProgramWorkoutByIdQueryHandler(
        IGenericRepository<Domain.Programs.ProgramWorkout> repository)
    {
        _repository = repository;
    }

    public async Task<Result<Guid?>> Handle(
        GetProgramWorkoutByIdQuery request,
        CancellationToken cancellationToken)
    {
        var programWorkoutId = await _repository.Get(x =>
                x.Id == request.ProgramWorkoutId &&
                x.ProgramId == request.ProgramId &&
                !x.IsDeleted)
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return Result<Guid?>.Success(programWorkoutId);
    }
}