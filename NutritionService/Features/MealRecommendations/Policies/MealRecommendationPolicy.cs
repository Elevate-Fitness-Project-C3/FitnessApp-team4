using System.Globalization;
using Microsoft.Extensions.Options;
using NutritionService.Enums;
using NutritionService.Features.CalorieTargets.Dtos;
using NutritionService.Features.MealRecommendations.Dtos;
using NutritionService.Features.Meals.Dtos;

namespace NutritionService.Features.MealRecommendations.Policies;

/// <summary>
/// Pure, deterministic strategy that ranks active catalog meals using the user's
/// NutritionGoal and estimated daily calorie target (when available), or falls back
/// transparently to active catalog browsing when TDEE or goal data is missing.
/// </summary>
public sealed class MealRecommendationPolicy(IOptions<MealRecommendationPolicyOptions> optionsAccessor)
    : IMealRecommendationPolicy
{
    private readonly MealRecommendationPolicyOptions _options = optionsAccessor.Value;

    public GetMealRecommendationsDto BuildRecommendations(
        IReadOnlyList<MealDetailsDto> activeMeals,
        DailyCalorieTargetDto calorieTarget,
        MealType? requestedMealType,
        int? requestedLimit)
    {
        ArgumentNullException.ThrowIfNull(activeMeals);
        ArgumentNullException.ThrowIfNull(calorieTarget);

        // Defense in depth: never recommend inactive meals even if passed directly (NT-04 AC 01).
        var eligible = activeMeals
            .Where(m => m.IsActive && (!requestedMealType.HasValue || m.MealType == requestedMealType.Value))
            .ToList();

        var effectiveLimit = Math.Clamp(requestedLimit ?? _options.DefaultLimit, 1, _options.MaxLimit);

        if (calorieTarget.Status == CalorieTargetStatus.Estimated &&
            calorieTarget.Goal.HasValue &&
            calorieTarget.EstimatedDailyCaloriesKcal is > 0)
        {
            return BuildPersonalized(
                eligible,
                calorieTarget.Goal.Value,
                calorieTarget.EstimatedDailyCaloriesKcal.Value,
                calorieTarget.Unit ?? "kcal/day",
                requestedMealType.HasValue,
                effectiveLimit);
        }

        if (calorieTarget.Goal.HasValue)
        {
            return BuildGoalOnlyFallback(
                eligible,
                calorieTarget.Goal.Value,
                calorieTarget.UnavailableReason,
                calorieTarget.ActionGuidance,
                requestedMealType.HasValue,
                effectiveLimit);
        }

        return BuildCatalogFallback(
            eligible,
            calorieTarget.UnavailableReason,
            calorieTarget.ActionGuidance,
            effectiveLimit);
    }

    private GetMealRecommendationsDto BuildPersonalized(
        List<MealDetailsDto> meals,
        NutritionGoal goal,
        int dailyTargetKcal,
        string dailyCaloriesUnit,
        bool isSingleMealType,
        int limit)
    {
        var evaluated = meals.Select(meal =>
        {
            var slotGuideKcal = (int)Math.Round(
                dailyTargetKcal * GetMealTypeShare(meal.MealType),
                MidpointRounding.AwayFromZero);

            var percentOfDaily = Math.Round(
                (decimal)meal.Calories / dailyTargetKcal * 100m,
                1,
                MidpointRounding.AwayFromZero);

            var distance = Math.Abs(meal.Calories - slotGuideKcal);

            return new EvaluatedMeal(meal, slotGuideKcal, percentOfDaily, distance);
        });

        IEnumerable<EvaluatedMeal> ordered = goal switch
        {
            NutritionGoal.GradualLoss => isSingleMealType
                ? evaluated
                    .OrderBy(e => e.Meal.Calories <= e.SlotGuideKcal ? 0 : 1)
                    .ThenByDescending(e => e.Meal.ProteinGrams)
                    .ThenBy(e => e.Distance)
                    .ThenBy(e => e.Meal.Calories)
                    .ThenBy(e => e.Meal.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(e => e.Meal.Id)
                : evaluated
                    .OrderBy(e => e.Meal.MealType)
                    .ThenBy(e => e.Meal.Calories <= e.SlotGuideKcal ? 0 : 1)
                    .ThenByDescending(e => e.Meal.ProteinGrams)
                    .ThenBy(e => e.Distance)
                    .ThenBy(e => e.Meal.Calories)
                    .ThenBy(e => e.Meal.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(e => e.Meal.Id),

            NutritionGoal.GradualGain => isSingleMealType
                ? evaluated
                    .OrderBy(e => e.Meal.Calories >= (int)Math.Round(e.SlotGuideKcal * 0.75m, MidpointRounding.AwayFromZero) ? 0 : 1)
                    .ThenBy(e => e.Distance)
                    .ThenByDescending(e => e.Meal.ProteinGrams)
                    .ThenByDescending(e => e.Meal.Calories)
                    .ThenBy(e => e.Meal.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(e => e.Meal.Id)
                : evaluated
                    .OrderBy(e => e.Meal.MealType)
                    .ThenBy(e => e.Meal.Calories >= (int)Math.Round(e.SlotGuideKcal * 0.75m, MidpointRounding.AwayFromZero) ? 0 : 1)
                    .ThenBy(e => e.Distance)
                    .ThenByDescending(e => e.Meal.ProteinGrams)
                    .ThenByDescending(e => e.Meal.Calories)
                    .ThenBy(e => e.Meal.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(e => e.Meal.Id),

            _ => isSingleMealType
                ? evaluated
                    .OrderBy(e => e.Distance)
                    .ThenByDescending(e => e.Meal.ProteinGrams)
                    .ThenBy(e => e.Meal.Calories)
                    .ThenBy(e => e.Meal.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(e => e.Meal.Id)
                : evaluated
                    .OrderBy(e => e.Meal.MealType)
                    .ThenBy(e => e.Distance)
                    .ThenByDescending(e => e.Meal.ProteinGrams)
                    .ThenBy(e => e.Meal.Calories)
                    .ThenBy(e => e.Meal.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(e => e.Meal.Id)
        };

        var items = ordered
            .Take(limit)
            .Select(e => new RecommendedMealItemDto(
                MealId: e.Meal.Id,
                Name: e.Meal.Name,
                MealType: e.Meal.MealType,
                Calories: e.Meal.Calories,
                CaloriesUnit: e.Meal.CaloriesUnit,
                ProteinGrams: e.Meal.ProteinGrams,
                ProteinUnit: e.Meal.ProteinUnit,
                MealSlotReferenceKcal: e.SlotGuideKcal,
                PercentOfDailyTarget: e.PercentOfDailyTarget,
                Reason: BuildPersonalizedReason(goal, e, dailyTargetKcal, dailyCaloriesUnit)))
            .ToList();

        return new GetMealRecommendationsDto(
            Mode: MealRecommendationMode.Personalized,
            IsPersonalized: true,
            Goal: goal,
            EstimatedDailyCaloriesKcal: dailyTargetKcal,
            DailyCaloriesUnit: dailyCaloriesUnit,
            MissingDataReason: CalorieTargetUnavailableReason.None,
            ActionGuidance: null,
            SingleMealDisclaimer: _options.SingleMealDisclaimer,
            Items: items,
            TotalCount: items.Count);
    }

    private GetMealRecommendationsDto BuildGoalOnlyFallback(
        List<MealDetailsDto> meals,
        NutritionGoal goal,
        CalorieTargetUnavailableReason missingReason,
        string? guidance,
        bool isSingleMealType,
        int limit)
    {
        IEnumerable<MealDetailsDto> ordered = goal switch
        {
            NutritionGoal.GradualLoss => isSingleMealType
                ? meals
                    .OrderBy(m => m.Calories)
                    .ThenByDescending(m => m.ProteinGrams)
                    .ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(m => m.Id)
                : meals
                    .OrderBy(m => m.MealType)
                    .ThenBy(m => m.Calories)
                    .ThenByDescending(m => m.ProteinGrams)
                    .ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(m => m.Id),

            NutritionGoal.GradualGain => isSingleMealType
                ? meals
                    .OrderByDescending(m => m.Calories)
                    .ThenByDescending(m => m.ProteinGrams)
                    .ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(m => m.Id)
                : meals
                    .OrderBy(m => m.MealType)
                    .ThenByDescending(m => m.Calories)
                    .ThenByDescending(m => m.ProteinGrams)
                    .ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(m => m.Id),

            _ => isSingleMealType
                ? meals
                    .OrderByDescending(m => m.ProteinGrams)
                    .ThenBy(m => m.Calories)
                    .ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(m => m.Id)
                : meals
                    .OrderBy(m => m.MealType)
                    .ThenByDescending(m => m.ProteinGrams)
                    .ThenBy(m => m.Calories)
                    .ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(m => m.Id)
        };

        var items = ordered
            .Take(limit)
            .Select(m => new RecommendedMealItemDto(
                MealId: m.Id,
                Name: m.Name,
                MealType: m.MealType,
                Calories: m.Calories,
                CaloriesUnit: m.CaloriesUnit,
                ProteinGrams: m.ProteinGrams,
                ProteinUnit: m.ProteinUnit,
                MealSlotReferenceKcal: null,
                PercentOfDailyTarget: null,
                Reason: string.Format(
                    CultureInfo.InvariantCulture,
                    "Active {0} meal sorted for {1} ({2} {3}, {4:0.##} {5} protein). Complete or update your Fitness Profile to add daily calorie target suitability.",
                    m.MealType,
                    goal,
                    m.Calories,
                    m.CaloriesUnit,
                    m.ProteinGrams,
                    m.ProteinUnit)))
            .ToList();

        var resolvedReason = missingReason == CalorieTargetUnavailableReason.None
            ? CalorieTargetUnavailableReason.TdeeUnavailable
            : missingReason;

        var resolvedGuidance = !string.IsNullOrWhiteSpace(guidance)
            ? guidance
            : "Your current TDEE is unavailable. You can still browse active meals; complete or update your Fitness Profile for personalized calorie suitability.";

        return new GetMealRecommendationsDto(
            Mode: MealRecommendationMode.GoalOnlyFallback,
            IsPersonalized: false,
            Goal: goal,
            EstimatedDailyCaloriesKcal: null,
            DailyCaloriesUnit: null,
            MissingDataReason: resolvedReason,
            ActionGuidance: resolvedGuidance,
            SingleMealDisclaimer: _options.SingleMealDisclaimer,
            Items: items,
            TotalCount: items.Count);
    }

    private GetMealRecommendationsDto BuildCatalogFallback(
        List<MealDetailsDto> meals,
        CalorieTargetUnavailableReason missingReason,
        string? guidance,
        int limit)
    {
        var items = meals
            .OrderBy(m => m.MealType)
            .ThenBy(m => m.Calories)
            .ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(m => m.Id)
            .Take(limit)
            .Select(m => new RecommendedMealItemDto(
                MealId: m.Id,
                Name: m.Name,
                MealType: m.MealType,
                Calories: m.Calories,
                CaloriesUnit: m.CaloriesUnit,
                ProteinGrams: m.ProteinGrams,
                ProteinUnit: m.ProteinUnit,
                MealSlotReferenceKcal: null,
                PercentOfDailyTarget: null,
                Reason: string.Format(
                    CultureInfo.InvariantCulture,
                    "Active {0} meal from the catalog ({1} {2}, {3:0.##} {4} protein). Set your nutrition goal and complete your Fitness Profile for personalized calorie suitability.",
                    m.MealType,
                    m.Calories,
                    m.CaloriesUnit,
                    m.ProteinGrams,
                    m.ProteinUnit)))
            .ToList();

        var resolvedReason = missingReason == CalorieTargetUnavailableReason.None
            ? CalorieTargetUnavailableReason.NutritionGoalNotSet
            : missingReason;

        var resolvedGuidance = !string.IsNullOrWhiteSpace(guidance)
            ? guidance
            : "No nutrition goal has been set yet. You can still browse active meals; set your nutrition goal and complete your Fitness Profile for personalized recommendations.";

        return new GetMealRecommendationsDto(
            Mode: MealRecommendationMode.CatalogFallback,
            IsPersonalized: false,
            Goal: null,
            EstimatedDailyCaloriesKcal: null,
            DailyCaloriesUnit: null,
            MissingDataReason: resolvedReason,
            ActionGuidance: resolvedGuidance,
            SingleMealDisclaimer: _options.SingleMealDisclaimer,
            Items: items,
            TotalCount: items.Count);
    }

    private decimal GetMealTypeShare(MealType mealType) =>
        mealType switch
        {
            MealType.Breakfast => _options.BreakfastShare,
            MealType.Lunch => _options.LunchShare,
            MealType.Dinner => _options.DinnerShare,
            MealType.Snack => _options.SnackShare,
            _ => 0.25m
        };

    private static string BuildPersonalizedReason(
        NutritionGoal goal,
        EvaluatedMeal evaluated,
        int dailyTargetKcal,
        string dailyCaloriesUnit)
    {
        var meal = evaluated.Meal;
        var prefix = goal switch
        {
            NutritionGoal.GradualLoss when meal.Calories <= evaluated.SlotGuideKcal =>
                $"Fits a {goal} {meal.MealType} guide",
            NutritionGoal.GradualLoss =>
                $"Closest {meal.MealType} option for {goal}",
            NutritionGoal.GradualGain =>
                $"Fits a {goal} {meal.MealType} guide",
            _ =>
                $"Balanced {goal} {meal.MealType} option"
        };

        return string.Format(
            CultureInfo.InvariantCulture,
            "{0} (~{1} {2}; {3} {2} is {4:0.#}% of your {5} {6} estimate) with {7:0.##} {8} protein.",
            prefix,
            evaluated.SlotGuideKcal,
            meal.CaloriesUnit,
            meal.Calories,
            evaluated.PercentOfDailyTarget,
            dailyTargetKcal,
            dailyCaloriesUnit,
            meal.ProteinGrams,
            meal.ProteinUnit);
    }

    private sealed record EvaluatedMeal(
        MealDetailsDto Meal,
        int SlotGuideKcal,
        decimal PercentOfDailyTarget,
        int Distance);
}
