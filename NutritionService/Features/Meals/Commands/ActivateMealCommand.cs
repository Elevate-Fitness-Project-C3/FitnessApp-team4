using MediatR;
using NutritionService.Common.Responses;
using NutritionService.Data.UnitOfWork;
using NutritionService.Features.Meals.Dtos;
using NutritionService.Repositories;

namespace NutritionService.Features.Meals.Commands;

public sealed record ActivateMealCommand(Guid Id)
    : IRequest<RequestResponse<MealStatusResultDto>>;

public sealed class ActivateMealCommandHandler(
    IMealRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ActivateMealCommand, RequestResponse<MealStatusResultDto>>
{
    public async Task<RequestResponse<MealStatusResultDto>> Handle(
        ActivateMealCommand request,
        CancellationToken cancellationToken)
    {
        return await unitOfWork.ExecuteAsync(async ct =>
        {
            var meal = await repository.GetTrackedByIdAsync(request.Id, ct);

            if (meal is null)
            {
                return RequestResponse<MealStatusResultDto>.Fail("Meal not found.", ErrorType.NotFound);
            }

            var message = "Meal activated successfully.";

            if (!meal.IsActive)
            {
                meal.IsActive = true;
                repository.Update(meal);
            }
            else
            {
                message = "Meal is already active.";
            }

            return RequestResponse<MealStatusResultDto>.Ok(
                new MealStatusResultDto(meal.Id, meal.Name, meal.IsActive, meal.UpdatedAtUtc),
                message);
        }, cancellationToken);
    }
}
