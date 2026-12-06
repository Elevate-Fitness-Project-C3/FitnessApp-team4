using FluentValidation;
using NutritionService.Entities;

namespace NutritionService.Features.Meals.Validation;

public sealed class MealValidator : AbstractValidator<Meal>
{
    public const int MaxNameLength = 150;

    public MealValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Meal name is required.")
            .MaximumLength(MaxNameLength)
            .WithMessage($"Meal name cannot exceed {MaxNameLength} characters.");

        RuleFor(x => x.MealType)
            .IsInEnum()
            .WithMessage("Meal type must be one of: Breakfast, Lunch, Dinner, or Snack.");

        RuleFor(x => x.Calories)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Meal calories must be zero or greater (kcal).");

        RuleFor(x => x.ProteinGrams)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Meal protein grams must be zero or greater (g).");
    }
}
