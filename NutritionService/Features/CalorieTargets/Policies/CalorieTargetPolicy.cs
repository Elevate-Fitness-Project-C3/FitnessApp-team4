using Microsoft.Extensions.Options;
using NutritionService.Enums;
using NutritionService.Features.CalorieTargets.Dtos;

namespace NutritionService.Features.CalorieTargets.Policies;

/// <summary>
/// Strategy implementation that translates Fitness Profile baseline TDEE and the user's
/// NutritionGoal into a general daily calorie estimate using configurable policy bounds.
/// </summary>
public sealed class CalorieTargetPolicy(IOptions<CalorieTargetPolicyOptions> optionsAccessor)
    : ICalorieTargetPolicy
{
    private readonly CalorieTargetPolicyOptions _options = optionsAccessor.Value;

    public CalorieTargetCalculationResultDto Calculate(NutritionGoal goal, decimal baselineTdeeKcal)
    {
        if (!Enum.IsDefined(goal))
        {
            throw new ArgumentOutOfRangeException(nameof(goal), goal, "Unsupported nutrition goal.");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(baselineTdeeKcal);

        var baselineRounded = (int)Math.Round(baselineTdeeKcal, MidpointRounding.AwayFromZero);

        var estimatedCalories = goal switch
        {
            NutritionGoal.Maintain => baselineRounded,
            NutritionGoal.GradualLoss => CalculateGradualLoss(baselineTdeeKcal, baselineRounded),
            NutritionGoal.GradualGain => (int)Math.Round(
                baselineTdeeKcal + _options.GradualGainSurplusKcal,
                MidpointRounding.AwayFromZero),
            _ => throw new ArgumentOutOfRangeException(nameof(goal), goal, "Unsupported nutrition goal.")
        };

        var adjustmentKcal = estimatedCalories - baselineRounded;

        return new CalorieTargetCalculationResultDto(
            Goal: goal,
            BaselineTdeeKcal: baselineTdeeKcal,
            EstimatedDailyCaloriesKcal: estimatedCalories,
            AdjustmentKcal: adjustmentKcal,
            Unit: _options.Unit,
            IsGeneralEstimate: true,
            Disclaimer: _options.Disclaimer);
    }

    private int CalculateGradualLoss(decimal baselineTdeeKcal, int baselineRounded)
    {
        var rawTarget = (int)Math.Round(
            baselineTdeeKcal - _options.GradualLossDeficitKcal,
            MidpointRounding.AwayFromZero);

        // Enforce the configured safety floor without ever recommending above baseline TDEE.
        var effectiveFloor = Math.Min(baselineRounded, _options.MinimumSafeCaloriesKcal);
        return Math.Max(effectiveFloor, rawTarget);
    }
}
