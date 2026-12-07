using MediatR;
using NutritionService.Common.Responses;
using NutritionService.Data.UnitOfWork;
using NutritionService.Features.Meals.Dtos;
using NutritionService.Repositories;

namespace NutritionService.Features.Meals.Commands;

public sealed record DeactivateMealCommand(Guid Id)
    : IRequest<RequestResponse<MealStatusResultDto>>;

/// <summary>
/// Soft delete: the row stays in the table with IsActive = false, so the meal Id is preserved.
/// </summary>
public sealed class DeactivateMealCommandHandler(
    IMealRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeactivateMealCommand, RequestResponse<MealStatusResultDto>>
{
    public async Task<RequestResponse<MealStatusResultDto>> Handle(
        DeactivateMealCommand request,
        CancellationToken cancellationToken)
    {
        return await unitOfWork.ExecuteAsync(async ct =>
        {
            var meal = await repository.GetTrackedByIdAsync(request.Id, ct);

            if (meal is null)
            {
                return RequestResponse<MealStatusResultDto>.Fail("Meal not found.", ErrorType.NotFound);
            }

            var message = "Meal deactivated successfully.";

            if (meal.IsActive)
            {
                repository.Deactivate(meal);
            }
            else
            {
                message = "Meal is already deactivated.";
            }

            return RequestResponse<MealStatusResultDto>.Ok(
                new MealStatusResultDto(meal.Id, meal.Name, meal.IsActive, meal.UpdatedAtUtc),
                message);
        }, cancellationToken);
    }
}
