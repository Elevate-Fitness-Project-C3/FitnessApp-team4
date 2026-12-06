using FluentValidation;
using NutritionService.Features.Meals.Commands;

namespace NutritionService.Features.Meals.Validation;

public sealed class DeactivateMealCommandValidator : AbstractValidator<DeactivateMealCommand>
{
    public DeactivateMealCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Meal id is required.");
    }
}
