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

        // When baseline TDEE is already below the configured safe floor, do not silently
        // bypass the safeguard or turn a weight-loss goal into a calorie surplus.
        if (goal == NutritionGoal.GradualLoss && baselineRounded < _options.MinimumSafeCaloriesKcal)
        {
            return new CalorieTargetCalculationResultDto(
                IsCalculable: false,
                Goal: goal,
                BaselineTdeeKcal: baselineTdeeKcal,
                EstimatedDailyCaloriesKcal: null,
                AdjustmentKcal: null,
                Unit: _options.Unit,
                IsGeneralEstimate: true,
                Disclaimer: _options.Disclaimer,
                UnavailableGuidance:
                    $"A gradual weight-loss calorie target cannot be calculated safely because your baseline TDEE ({baselineRounded} {_options.Unit}) is below the configured minimum safeguard ({_options.MinimumSafeCaloriesKcal} {_options.Unit}). Please verify your Fitness Profile inputs or choose Maintain.");
        }

        var estimatedCalories = goal switch
        {
            NutritionGoal.Maintain => baselineRounded,
            NutritionGoal.GradualLoss => Math.Max(
                _options.MinimumSafeCaloriesKcal,
                (int)Math.Round(baselineTdeeKcal - _options.GradualLossDeficitKcal, MidpointRounding.AwayFromZero)),
            NutritionGoal.GradualGain => (int)Math.Round(
                baselineTdeeKcal + _options.GradualGainSurplusKcal,
                MidpointRounding.AwayFromZero),
            _ => throw new ArgumentOutOfRangeException(nameof(goal), goal, "Unsupported nutrition goal.")
        };

        var adjustmentKcal = estimatedCalories - baselineRounded;

        return new CalorieTargetCalculationResultDto(
            IsCalculable: true,
            Goal: goal,
            BaselineTdeeKcal: baselineTdeeKcal,
            EstimatedDailyCaloriesKcal: estimatedCalories,
            AdjustmentKcal: adjustmentKcal,
            Unit: _options.Unit,
            IsGeneralEstimate: true,
            Disclaimer: _options.Disclaimer);
    }
}
