using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.Common.Models;
using TrainingService.Application.Workouts.Dtos;
using TrainingService.Domain.Workouts;

namespace TrainingService.Application.Workouts.Queries.GetAll;

public class GetAllWorkoutsQueryHandler
    : IRequestHandler<
        GetAllWorkoutsQuery,
        Result<PaginatedResult<WorkoutDto>>>
{
    private const int MaxPageSize = 100;

    private readonly IGenericRepository<Workout> _repository;

    public GetAllWorkoutsQueryHandler(
        IGenericRepository<Workout> repository)
    {
        _repository = repository;
    }

    public async Task<Result<PaginatedResult<WorkoutDto>>> Handle(
        GetAllWorkoutsQuery request,
        CancellationToken cancellationToken)
    {
        var validationErrors = new List<ValidationError>();

        if (request.Page < 1)
        {
            validationErrors.Add(new ValidationError(
                nameof(request.Page),
                "Page must be greater than or equal to 1."));
        }

        if (request.PageSize < 1 || request.PageSize > MaxPageSize)
        {
            validationErrors.Add(new ValidationError(
                nameof(request.PageSize),
                $"PageSize must be between 1 and {MaxPageSize}."));
        }

        if (validationErrors.Count > 0)
        {
            return Result<PaginatedResult<WorkoutDto>>.Invalid(
                validationErrors);
        }

        var offset = ((long)request.Page - 1) * request.PageSize;

        if (offset > int.MaxValue)
        {
            return Result<PaginatedResult<WorkoutDto>>.Invalid(
                new ValidationError(
                    nameof(request.Page),
                    "The requested page offset is too large."));
        }

        var skip = (int)offset;

        var query = _repository
            .Get(workout => !workout.IsDeleted)
            .AsNoTracking();

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(workout => workout.CreatedAt)
            .ThenBy(workout => workout.Id)
            .Skip(skip)
            .Take(request.PageSize)
            .Select(workout => new WorkoutDto(
                workout.Id,
                workout.Title,
                workout.Difficulty,
                workout.EstimatedDuration,
                workout.CreatedAt,
                workout.UpdatedAt,
                workout.WorkoutExercises
                    .Where(we => !we.IsDeleted && !we.Exercise.IsDeleted)
                    .OrderBy(we => we.Order)
                    .Select(we => new WorkoutExerciseDto(
                        we.Id,
                        we.ExerciseId,
                        we.Exercise.Name,
                        we.Order,
                        we.Sets,
                        we.Reps,
                        we.Duration
                    ))
                    .ToList()
            ))
            .ToListAsync(cancellationToken);

        var paginatedResult = PaginatedResult<WorkoutDto>.Create(
            items,
            totalCount,
            request.Page,
            request.PageSize);

        return Result<PaginatedResult<WorkoutDto>>.Success(
            paginatedResult);
    }
}