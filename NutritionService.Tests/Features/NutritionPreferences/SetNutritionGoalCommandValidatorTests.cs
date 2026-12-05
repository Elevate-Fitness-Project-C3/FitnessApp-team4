using NutritionService.Enums;
using NutritionService.Features.NutritionPreferences.Commands;
using NutritionService.Features.NutritionPreferences.Validation;
using Xunit;

namespace NutritionService.Tests.Features.NutritionPreferences;

public sealed class SetNutritionGoalCommandValidatorTests
{
    private readonly SetNutritionGoalCommandValidator _validator = new();

    [Theory]
    [InlineData(NutritionGoal.Maintain)]
    [InlineData(NutritionGoal.GradualLoss)]
    [InlineData(NutritionGoal.GradualGain)]
    public void Validate_SupportedGoals_Passes(NutritionGoal goal)
    {
        var result = _validator.Validate(new SetNutritionGoalCommand(goal));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData((NutritionGoal)0)]
    [InlineData((NutritionGoal)99)]
    public void Validate_UnsupportedGoals_Fails(NutritionGoal invalidGoal)
    {
        var result = _validator.Validate(new SetNutritionGoalCommand(invalidGoal));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(SetNutritionGoalCommand.Goal));
    }
}
