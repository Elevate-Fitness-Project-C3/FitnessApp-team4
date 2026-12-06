using FluentValidation;
using NutritionService.Features.Meals.Queries;

namespace NutritionService.Features.Meals.Validation;

public sealed class BrowseMealsQueryValidator : AbstractValidator<BrowseMealsQuery>
{
    public const int MaxSearchLength = 100;

    public BrowseMealsQueryValidator()
    {
        RuleFor(x => x.MealType)
            .IsInEnum()
            .When(x => x.MealType.HasValue)
            .WithMessage("Meal type must be one of: Breakfast, Lunch, Dinner, or Snack.");

        RuleFor(x => x.MaxCalories)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxCalories.HasValue)
            .WithMessage("Max calories must be zero or greater (kcal).");

        RuleFor(x => x.Search)
            .MaximumLength(MaxSearchLength)
            .WithMessage($"Search text cannot exceed {MaxSearchLength} characters.");
    }
}
