using FluentValidation;
using NutritionService.Features.Meals.Commands;

namespace NutritionService.Features.Meals.Validation;

public sealed class UpdateMealCommandValidator : AbstractValidator<UpdateMealCommand>
{
    public UpdateMealCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Meal id is required.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Meal name is required.")
            .MaximumLength(MealValidator.MaxNameLength)
            .WithMessage($"Meal name cannot exceed {MealValidator.MaxNameLength} characters.");

        RuleFor(x => x.MealType)
            .IsInEnum()
            .WithMessage("Meal type must be one of: Breakfast, Lunch, Dinner, or Snack.");

        RuleFor(x => x.Calories)
            .InclusiveBetween(0, 10000)
            .WithMessage("Meal calories must be between 0 and 10000 (kcal).");

        RuleFor(x => x.ProteinGrams)
            .InclusiveBetween(0m, 1000m)
            .WithMessage("Meal protein must be between 0 and 1000 (g).")
            .PrecisionScale(8, 2, false)
            .WithMessage("Meal protein can have at most 2 decimal places.");
    }
}
