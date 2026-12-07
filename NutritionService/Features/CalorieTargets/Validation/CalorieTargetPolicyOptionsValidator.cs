using FluentValidation;
using NutritionService.Features.CalorieTargets.Policies;

namespace NutritionService.Features.CalorieTargets.Validation;

public sealed class CalorieTargetPolicyOptionsValidator : AbstractValidator<CalorieTargetPolicyOptions>
{
    public CalorieTargetPolicyOptionsValidator()
    {
        RuleFor(x => x.GradualLossDeficitKcal)
            .InclusiveBetween(1, 1000)
            .WithMessage("GradualLossDeficitKcal must be between 1 and 1000 kcal.");

        RuleFor(x => x.GradualGainSurplusKcal)
            .InclusiveBetween(1, 1000)
            .WithMessage("GradualGainSurplusKcal must be between 1 and 1000 kcal.");

        RuleFor(x => x.MinimumSafeCaloriesKcal)
            .InclusiveBetween(800, 2500)
            .WithMessage("MinimumSafeCaloriesKcal must be between 800 and 2500 kcal.");

        RuleFor(x => x.Unit)
            .NotEmpty()
            .MaximumLength(32);

        RuleFor(x => x.Disclaimer)
            .NotEmpty()
            .MaximumLength(500);
    }
}
