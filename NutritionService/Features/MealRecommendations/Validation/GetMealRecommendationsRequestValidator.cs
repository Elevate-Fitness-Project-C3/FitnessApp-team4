using FluentValidation;
using NutritionService.Features.MealRecommendations.Orchestrators;

namespace NutritionService.Features.MealRecommendations.Validation;

public sealed class GetMealRecommendationsRequestValidator
    : AbstractValidator<GetMealRecommendationsRequest>
{
    public const int MaxAllowedLimit = 50;

    public GetMealRecommendationsRequestValidator()
    {
        RuleFor(x => x.MealType)
            .IsInEnum()
            .When(x => x.MealType.HasValue)
            .WithMessage("Meal type must be one of: Breakfast, Lunch, Dinner, or Snack.");

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, MaxAllowedLimit)
            .When(x => x.Limit.HasValue)
            .WithMessage($"Limit must be between 1 and {MaxAllowedLimit}.");
    }
}
