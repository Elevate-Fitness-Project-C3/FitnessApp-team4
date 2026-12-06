using FluentValidation;
using NutritionService.Features.MealRecommendations.Policies;

namespace NutritionService.Features.MealRecommendations.Validation;

public sealed class MealRecommendationPolicyOptionsValidator
    : AbstractValidator<MealRecommendationPolicyOptions>
{
    private const decimal ShareSumTolerance = 0.001m;

    public MealRecommendationPolicyOptionsValidator()
    {
        RuleFor(x => x.BreakfastShare)
            .ExclusiveBetween(0m, 1m)
            .WithMessage("BreakfastShare must be between 0 and 1.");

        RuleFor(x => x.LunchShare)
            .ExclusiveBetween(0m, 1m)
            .WithMessage("LunchShare must be between 0 and 1.");

        RuleFor(x => x.DinnerShare)
            .ExclusiveBetween(0m, 1m)
            .WithMessage("DinnerShare must be between 0 and 1.");

        RuleFor(x => x.SnackShare)
            .ExclusiveBetween(0m, 1m)
            .WithMessage("SnackShare must be between 0 and 1.");

        RuleFor(x => x)
            .Must(x => Math.Abs((x.BreakfastShare + x.LunchShare + x.DinnerShare + x.SnackShare) - 1m) <= ShareSumTolerance)
            .WithMessage("Meal type shares (Breakfast, Lunch, Dinner, Snack) must sum to 1.0.");

        RuleFor(x => x.DefaultLimit)
            .GreaterThan(0)
            .LessThanOrEqualTo(x => x.MaxLimit)
            .WithMessage("DefaultLimit must be positive and less than or equal to MaxLimit.");

        RuleFor(x => x.MaxLimit)
            .InclusiveBetween(1, 100)
            .WithMessage("MaxLimit must be between 1 and 100.");

        RuleFor(x => x.SingleMealDisclaimer)
            .NotEmpty()
            .MaximumLength(500);
    }
}
