using FluentValidation;
using NutritionService.Features.Meals.Queries;

namespace NutritionService.Features.Meals.Validation;

public sealed class GetMealByIdQueryValidator : AbstractValidator<GetMealByIdQuery>
{
    public GetMealByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Meal id is required.");
    }
}
