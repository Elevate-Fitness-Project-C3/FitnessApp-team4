using FluentValidation;
using NutritionService.Features.Meals.Commands;

namespace NutritionService.Features.Meals.Validation;

public sealed class ActivateMealCommandValidator : AbstractValidator<ActivateMealCommand>
{
    public ActivateMealCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Meal id is required.");
    }
}
