using Ardalis.Result;
using MediatR;

namespace TrainingService.Application.Programs.Queries.GetRecommendedPrograms;

public sealed record GetRecommendedProgramsQuery : IRequest<Result<ProgramRecommendationsResponse>>;
