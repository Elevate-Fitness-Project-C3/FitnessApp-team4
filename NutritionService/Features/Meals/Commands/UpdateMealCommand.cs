using FluentValidation;
using MediatR;
using NutritionService.Common.Responses;
using NutritionService.Data.UnitOfWork;
using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Features.Meals.Dtos;
using NutritionService.Repositories;

namespace NutritionService.Features.Meals.Commands;

public sealed record UpdateMealCommand(
    Guid Id,
    string Name,
    MealType MealType,
    int Calories,
    decimal ProteinGrams)
    : IRequest<RequestResponse<MealDetailsDto>>;

public sealed class UpdateMealCommandHandler(
    IMealRepository repository,
    IUnitOfWork unitOfWork,
    IValidator<Meal> entityValidator)
    : IRequestHandler<UpdateMealCommand, RequestResponse<MealDetailsDto>>
{
    public async Task<RequestResponse<MealDetailsDto>> Handle(
        UpdateMealCommand request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        return await unitOfWork.ExecuteAsync(async ct =>
        {
            var meal = await repository.GetTrackedByIdAsync(request.Id, ct);

            if (meal is null)
            {
                return RequestResponse<MealDetailsDto>.Fail("Meal not found.", ErrorType.NotFound);
            }

            // A deactivated meal must be activated first, then edited.
            if (!meal.IsActive)
            {
                return RequestResponse<MealDetailsDto>.Fail(
                    "Deactivated meals cannot be edited. Activate the meal first.",
                    ErrorType.Conflict);
            }

            if (await repository.ExistsByNameAsync(name, meal.Id, ct))
            {
                return RequestResponse<MealDetailsDto>.Fail(
                    "Another meal with the same name already exists.",
                    ErrorType.Conflict);
            }

            meal.Name = name;
            meal.MealType = request.MealType;
            meal.Calories = request.Calories;
            meal.ProteinGrams = request.ProteinGrams;

            await entityValidator.ValidateAndThrowAsync(meal, ct);
            repository.Update(meal);

            return RequestResponse<MealDetailsDto>.Ok(
                MealDetailsDto.FromEntity(meal),
                "Meal updated successfully.");
        }, cancellationToken);
    }
}
