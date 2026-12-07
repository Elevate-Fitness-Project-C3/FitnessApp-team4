using Microsoft.Extensions.Options;
using NutritionService.Enums;
using NutritionService.Features.CalorieTargets.Policies;
using NutritionService.Features.CalorieTargets.Validation;
using Xunit;

namespace NutritionService.Tests.Features.CalorieTargets;

public sealed class CalorieTargetPolicyTests
{
    private static CalorieTargetPolicy CreatePolicy(CalorieTargetPolicyOptions? options = null) =>
        new(Options.Create(options ?? new CalorieTargetPolicyOptions()));

    [Fact]
    public void Calculate_Maintain_ReturnsBaselineTdeeWithZeroAdjustmentAndDisclaimer()
    {
        var policy = CreatePolicy();

        var result = policy.Calculate(NutritionGoal.Maintain, 2635.4m);

        Assert.Equal(NutritionGoal.Maintain, result.Goal);
        Assert.Equal(2635.4m, result.BaselineTdeeKcal);
        Assert.Equal(2635, result.EstimatedDailyCaloriesKcal);
        Assert.Equal(0, result.AdjustmentKcal);
        Assert.Equal("kcal/day", result.Unit);
        Assert.True(result.IsGeneralEstimate);
        Assert.Contains("not a personalized medical", result.Disclaimer, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Calculate_GradualLoss_SubtractsConfiguredDeficit()
    {
        var policy = CreatePolicy(new CalorieTargetPolicyOptions
        {
            GradualLossDeficitKcal = 350,
            MinimumSafeCaloriesKcal = 1200
        });

        var result = policy.Calculate(NutritionGoal.GradualLoss, 2500m);

        Assert.Equal(2150, result.EstimatedDailyCaloriesKcal);
        Assert.Equal(-350, result.AdjustmentKcal);
    }

    [Fact]
    public void Calculate_GradualLoss_EnforcesMinimumSafeCaloriesFloor()
    {
        var policy = CreatePolicy(new CalorieTargetPolicyOptions
        {
            GradualLossDeficitKcal = 400,
            MinimumSafeCaloriesKcal = 1200
        });

        var result = policy.Calculate(NutritionGoal.GradualLoss, 1350m);

        Assert.Equal(1200, result.EstimatedDailyCaloriesKcal);
        Assert.Equal(-150, result.AdjustmentKcal);
    }

    [Fact]
    public void Calculate_GradualLoss_WhenBaselineAlreadyBelowFloor_ReturnsNotCalculableInsteadOfBypassingFloor()
    {
        var policy = CreatePolicy(new CalorieTargetPolicyOptions
        {
            GradualLossDeficitKcal = 300,
            MinimumSafeCaloriesKcal = 1200
        });

        var result = policy.Calculate(NutritionGoal.GradualLoss, 1100m);

        Assert.False(result.IsCalculable);
        Assert.Null(result.EstimatedDailyCaloriesKcal);
        Assert.Null(result.AdjustmentKcal);
        Assert.Contains("1200", result.UnavailableGuidance);
        Assert.Contains("not a personalized medical", result.Disclaimer, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Calculate_GradualGain_AddsConfiguredSurplus()
    {
        var policy = CreatePolicy(new CalorieTargetPolicyOptions
        {
            GradualGainSurplusKcal = 250
        });

        var result = policy.Calculate(NutritionGoal.GradualGain, 2400m);

        Assert.Equal(2650, result.EstimatedDailyCaloriesKcal);
        Assert.Equal(250, result.AdjustmentKcal);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-500)]
    public void Calculate_NonPositiveTdee_ThrowsArgumentOutOfRangeException(decimal tdee)
    {
        var policy = CreatePolicy();

        Assert.Throws<ArgumentOutOfRangeException>(() => policy.Calculate(NutritionGoal.Maintain, tdee));
    }

    [Fact]
    public void PolicyOptionsValidator_DefaultOptions_Passes()
    {
        var validator = new CalorieTargetPolicyOptionsValidator();

        var validation = validator.Validate(new CalorieTargetPolicyOptions());

        Assert.True(validation.IsValid);
    }

    [Theory]
    [InlineData(0, 300, 1200)]
    [InlineData(1500, 300, 1200)]
    [InlineData(300, 0, 1200)]
    [InlineData(300, 300, 500)]
    public void PolicyOptionsValidator_OutOfRangeBounds_Fails(int deficit, int surplus, int floor)
    {
        var validator = new CalorieTargetPolicyOptionsValidator();
        var options = new CalorieTargetPolicyOptions
        {
            GradualLossDeficitKcal = deficit,
            GradualGainSurplusKcal = surplus,
            MinimumSafeCaloriesKcal = floor
        };

        var validation = validator.Validate(options);

        Assert.False(validation.IsValid);
    }
}
