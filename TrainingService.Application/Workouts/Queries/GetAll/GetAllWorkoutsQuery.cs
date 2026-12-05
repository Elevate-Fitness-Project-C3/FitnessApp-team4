using Ardalis.Result;
using MediatR;
using TrainingService.Application.Common.Models;
using TrainingService.Application.Workouts.Dtos;

namespace TrainingService.Application.Workouts.Queries.GetAll;

public record GetAllWorkoutsQuery(
    int Page = 1,
    int PageSize = 10
) : IRequest<Result<PaginatedResult<WorkoutDto>>>;