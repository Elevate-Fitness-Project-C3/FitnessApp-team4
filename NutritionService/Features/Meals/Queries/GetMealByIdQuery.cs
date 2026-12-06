using MediatR;
using NutritionService.Common.Responses;
using NutritionService.Features.Meals.Dtos;
using NutritionService.Repositories;

namespace NutritionService.Features.Meals.Queries;

public sealed record GetMealByIdQuery(Guid Id)
    : IRequest<RequestResponse<MealDetailsDto>>;

public sealed class GetMealByIdQueryHandler(IMealRepository repository)
    : IRequestHandler<GetMealByIdQuery, RequestResponse<MealDetailsDto>>
{
    public async Task<RequestResponse<MealDetailsDto>> Handle(
        GetMealByIdQuery request,
        CancellationToken cancellationToken)
    {
        var meal = await repository.GetByIdAsync(request.Id, activeOnly: true, cancellationToken);

        return meal is null
            ? RequestResponse<MealDetailsDto>.Fail("Meal not found.", ErrorType.NotFound)
            : RequestResponse<MealDetailsDto>.Ok(MealDetailsDto.FromDto(meal), "Meal retrieved successfully.");
    }
}
