using FluentValidation;
using NutritionService.Entities;

namespace NutritionService.Features.NutritionPreferences.Validation;

public sealed class NutritionPreferenceValidator : AbstractValidator<NutritionPreference>
{
    public const int MaxUserIdLength = 450;

    public NutritionPreferenceValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("UserId is required.")
            .MaximumLength(MaxUserIdLength)
            .WithMessage($"UserId cannot exceed {MaxUserIdLength} characters.");

        RuleFor(x => x.Goal)
            .IsInEnum()
            .WithMessage("Nutrition goal must be one of: Maintain, GradualLoss, or GradualGain.");
    }
}
