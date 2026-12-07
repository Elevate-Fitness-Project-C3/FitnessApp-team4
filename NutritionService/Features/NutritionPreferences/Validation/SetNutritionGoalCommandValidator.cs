using FluentValidation;
using NutritionService.Features.NutritionPreferences.Commands;

namespace NutritionService.Features.NutritionPreferences.Validation;

public sealed class SetNutritionGoalCommandValidator : AbstractValidator<SetNutritionGoalCommand>
{
    public SetNutritionGoalCommandValidator()
    {
        RuleFor(x => x.Goal)
            .IsInEnum()
            .WithMessage("Nutrition goal must be one of: Maintain, GradualLoss, or GradualGain.");
    }
}
