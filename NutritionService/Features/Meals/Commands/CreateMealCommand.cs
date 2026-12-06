using FluentValidation;
using MediatR;
using NutritionService.Common.Responses;
using NutritionService.Data.UnitOfWork;
using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Features.Meals.Dtos;
using NutritionService.Repositories;

namespace NutritionService.Features.Meals.Commands;

public sealed record CreateMealCommand(
    string Name,
    MealType MealType,
    int Calories,
    decimal ProteinGrams)
    : IRequest<RequestResponse<MealDetailsDto>>;

public sealed class CreateMealCommandHandler(
    IMealRepository repository,
    IUnitOfWork unitOfWork,
    IValidator<Meal> entityValidator)
    : IRequestHandler<CreateMealCommand, RequestResponse<MealDetailsDto>>
{
    public async Task<RequestResponse<MealDetailsDto>> Handle(
        CreateMealCommand request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        return await unitOfWork.ExecuteAsync(async ct =>
        {
            if (await repository.ExistsByNameAsync(name, cancellationToken: ct))
            {
                return RequestResponse<MealDetailsDto>.Fail(
                    "A meal with the same name already exists (it may be deactivated).",
                    ErrorType.Conflict);
            }

            var meal = new Meal
            {
                Name = name,
                MealType = request.MealType,
                Calories = request.Calories,
                ProteinGrams = request.ProteinGrams,
                IsActive = true
            };

            await entityValidator.ValidateAndThrowAsync(meal, ct);
            repository.Add(meal);

            return RequestResponse<MealDetailsDto>.Ok(
                MealDetailsDto.FromEntity(meal),
                "Meal created successfully.");
        }, cancellationToken);
    }
}
