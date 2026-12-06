using Microsoft.Extensions.Options;
using NutritionService.Enums;
using NutritionService.Features.CalorieTargets.Dtos;
using NutritionService.Features.MealRecommendations.Orchestrators;
using NutritionService.Features.MealRecommendations.Policies;
using NutritionService.Features.MealRecommendations.Validation;
using NutritionService.Features.Meals.Dtos;
using Xunit;

namespace NutritionService.Tests.Features.MealRecommendations;

public sealed class MealRecommendationPolicyTests
{
    private static MealRecommendationPolicy CreatePolicy(MealRecommendationPolicyOptions? options = null) =>
        new(Options.Create(options ?? new MealRecommendationPolicyOptions()));

    private static MealDetailsDto MakeMeal(
        string name,
        MealType type,
        int calories,
        decimal protein,
        bool isActive = true) =>
        new(
            Guid.NewGuid(),
            name,
            type,
            calories,
            MealUnits.Calories,
            protein,
            MealUnits.Protein,
            isActive,
            DateTime.UtcNow);

    private static DailyCalorieTargetDto EstimatedTarget(NutritionGoal goal, int dailyCalories) =>
        new(
            Status: CalorieTargetStatus.Estimated,
            UnavailableReason: CalorieTargetUnavailableReason.None,
            Goal: goal,
            BaselineTdeeKcal: dailyCalories,
            EstimatedDailyCaloriesKcal: dailyCalories,
            AdjustmentKcal: 0,
            Unit: "kcal/day",
            IsGeneralEstimate: true,
            Disclaimer: "General estimate.",
            ActionGuidance: null,
            TdeeCalculatedAtUtc: DateTime.UtcNow);

    [Fact]
    public void BuildRecommendations_PersonalizedGradualLoss_PrioritizesWithinSlotGuideAndHigherProtein()
    {
        var policy = CreatePolicy();
        // Daily target = 2000 kcal -> Lunch share (35%) = 700 kcal guide
        var meals = new[]
        {
            MakeMeal("Heavy Burger", MealType.Lunch, 900, 45m),       // above 700 guide
            MakeMeal("Light Salad", MealType.Lunch, 450, 20m),        // within guide, lower protein
            MakeMeal("Grilled Chicken Bowl", MealType.Lunch, 550, 45m) // within guide, highest protein
        };

        var result = policy.BuildRecommendations(
            meals,
            EstimatedTarget(NutritionGoal.GradualLoss, 2000),
            MealType.Lunch,
            requestedLimit: null);

        Assert.Equal(MealRecommendationMode.Personalized, result.Mode);
        Assert.True(result.IsPersonalized);
        Assert.Equal(2000, result.EstimatedDailyCaloriesKcal);
        Assert.Equal("kcal/day", result.DailyCaloriesUnit);
        Assert.Contains("not a full day", result.SingleMealDisclaimer, StringComparison.OrdinalIgnoreCase);

        Assert.Equal(3, result.TotalCount);
        Assert.Equal("Grilled Chicken Bowl", result.Items[0].Name);
        Assert.Equal("Light Salad", result.Items[1].Name);
        Assert.Equal("Heavy Burger", result.Items[2].Name);

        Assert.Equal(700, result.Items[0].MealSlotReferenceKcal);
        Assert.Equal(27.5m, result.Items[0].PercentOfDailyTarget);
        Assert.Contains("27.5%", result.Items[0].Reason);
        Assert.Contains("45 g protein", result.Items[0].Reason);
    }

    [Fact]
    public void BuildRecommendations_PersonalizedGradualGain_PrioritizesMealsNearHighSlotGuide()
    {
        var policy = CreatePolicy();
        // Daily target = 2800 kcal -> Lunch share (35%) = 980 kcal guide
        var meals = new[]
        {
            MakeMeal("Tiny Salad", MealType.Lunch, 300, 15m),
            MakeMeal("Steak Rice Bowl", MealType.Lunch, 850, 50m),
            MakeMeal("Chicken Wrap", MealType.Lunch, 550, 35m)
        };

        var result = policy.BuildRecommendations(
            meals,
            EstimatedTarget(NutritionGoal.GradualGain, 2800),
            MealType.Lunch,
            requestedLimit: null);

        Assert.Equal("Steak Rice Bowl", result.Items[0].Name);
    }

    [Fact]
    public void BuildRecommendations_PersonalizedMaintain_PrioritizesClosestToSlotGuide()
    {
        var policy = CreatePolicy();
        // Daily target = 2000 kcal -> Breakfast share (25%) = 500 kcal guide
        var meals = new[]
        {
            MakeMeal("Light Yogurt", MealType.Breakfast, 200, 18m),
            MakeMeal("Balanced Eggs & Oats", MealType.Breakfast, 490, 28m),
            MakeMeal("Huge Platter", MealType.Breakfast, 850, 35m)
        };

        var result = policy.BuildRecommendations(
            meals,
            EstimatedTarget(NutritionGoal.Maintain, 2000),
            MealType.Breakfast,
            requestedLimit: null);

        Assert.Equal("Balanced Eggs & Oats", result.Items[0].Name);
    }

    [Fact]
    public void BuildRecommendations_GoalSetWithoutTdee_ReturnsGoalOnlyFallbackWithMissingDataReason()
    {
        var policy = CreatePolicy();
        var meals = new[]
        {
            MakeMeal("High Cal Lunch", MealType.Lunch, 650, 40m),
            MakeMeal("Low Cal Lunch", MealType.Lunch, 400, 30m)
        };
        var unavailableTarget = new DailyCalorieTargetDto(
            Status: CalorieTargetStatus.Unavailable,
            UnavailableReason: CalorieTargetUnavailableReason.ProfileIncomplete,
            Goal: NutritionGoal.GradualLoss,
            BaselineTdeeKcal: null,
            EstimatedDailyCaloriesKcal: null,
            AdjustmentKcal: null,
            Unit: null,
            IsGeneralEstimate: true,
            Disclaimer: null,
            ActionGuidance: "Complete your Fitness Profile.",
            TdeeCalculatedAtUtc: null);

        var result = policy.BuildRecommendations(meals, unavailableTarget, MealType.Lunch, null);

        Assert.Equal(MealRecommendationMode.GoalOnlyFallback, result.Mode);
        Assert.False(result.IsPersonalized);
        Assert.Equal(NutritionGoal.GradualLoss, result.Goal);
        Assert.Equal(CalorieTargetUnavailableReason.ProfileIncomplete, result.MissingDataReason);
        Assert.Equal("Complete your Fitness Profile.", result.ActionGuidance);
        Assert.Null(result.EstimatedDailyCaloriesKcal);
        Assert.Equal("Low Cal Lunch", result.Items[0].Name);
        Assert.Null(result.Items[0].PercentOfDailyTarget);
    }

    [Fact]
    public void BuildRecommendations_NoGoalAndNoTdee_ReturnsCatalogFallbackAndExcludesInactiveMeals()
    {
        var policy = CreatePolicy();
        var meals = new[]
        {
            MakeMeal("Inactive Cheap Meal", MealType.Snack, 50, 5m, isActive: false),
            MakeMeal("Mixed Nuts", MealType.Snack, 220, 7m, isActive: true),
            MakeMeal("Boiled Eggs", MealType.Snack, 160, 12m, isActive: true)
        };
        var missingGoalTarget = new DailyCalorieTargetDto(
            Status: CalorieTargetStatus.Unavailable,
            UnavailableReason: CalorieTargetUnavailableReason.NutritionGoalNotSet,
            Goal: null,
            BaselineTdeeKcal: null,
            EstimatedDailyCaloriesKcal: null,
            AdjustmentKcal: null,
            Unit: null,
            IsGeneralEstimate: true,
            Disclaimer: null,
            ActionGuidance: "Set your nutrition goal first.",
            TdeeCalculatedAtUtc: null);

        var result = policy.BuildRecommendations(meals, missingGoalTarget, null, null);

        Assert.Equal(MealRecommendationMode.CatalogFallback, result.Mode);
        Assert.False(result.IsPersonalized);
        Assert.Equal(CalorieTargetUnavailableReason.NutritionGoalNotSet, result.MissingDataReason);
        Assert.Equal(2, result.TotalCount);
        Assert.DoesNotContain(result.Items, i => i.Name == "Inactive Cheap Meal");
        Assert.Equal("Boiled Eggs", result.Items[0].Name);
    }

    [Fact]
    public void PolicyOptionsValidator_ValidDefaultOptions_Passes()
    {
        var validator = new MealRecommendationPolicyOptionsValidator();

        Assert.True(validator.Validate(new MealRecommendationPolicyOptions()).IsValid);
    }

    [Fact]
    public void PolicyOptionsValidator_SharesNotSummingToOne_Fails()
    {
        var validator = new MealRecommendationPolicyOptionsValidator();
        var invalid = new MealRecommendationPolicyOptions
        {
            BreakfastShare = 0.50m,
            LunchShare = 0.50m,
            DinnerShare = 0.30m,
            SnackShare = 0.10m
        };

        Assert.False(validator.Validate(invalid).IsValid);
    }

    [Theory]
    [InlineData(null, null, true)]
    [InlineData(MealType.Lunch, 10, true)]
    [InlineData(null, 0, false)]
    [InlineData(null, 51, false)]
    [InlineData((MealType)99, 10, false)]
    public void RequestValidator_ChecksOptionalMealTypeAndLimit(MealType? mealType, int? limit, bool expectedValid)
    {
        var validator = new GetMealRecommendationsRequestValidator();

        var result = validator.Validate(new GetMealRecommendationsRequest(mealType, limit));

        Assert.Equal(expectedValid, result.IsValid);
    }

    [Fact]
    public void BuildRecommendations_WhenCaloriesProteinAndNameTie_OrdersDeterministicallyByMealId()
    {
        var policy = CreatePolicy();
        var smallerId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        var largerId = Guid.Parse("00000000-0000-0000-0000-000000000002");

        var meals = new[]
        {
            new MealDetailsDto(largerId, "Same Meal", MealType.Lunch, 500, MealUnits.Calories, 30m, MealUnits.Protein, true, DateTime.UtcNow),
            new MealDetailsDto(smallerId, "Same Meal", MealType.Lunch, 500, MealUnits.Calories, 30m, MealUnits.Protein, true, DateTime.UtcNow)
        };

        var personalized = policy.BuildRecommendations(
            meals,
            EstimatedTarget(NutritionGoal.Maintain, 2000),
            MealType.Lunch,
            null);

        Assert.Equal(smallerId, personalized.Items[0].MealId);
        Assert.Equal(largerId, personalized.Items[1].MealId);

        var fallbackTarget = new DailyCalorieTargetDto(
            Status: CalorieTargetStatus.Unavailable,
            UnavailableReason: CalorieTargetUnavailableReason.ProfileIncomplete,
            Goal: NutritionGoal.GradualLoss,
            BaselineTdeeKcal: null,
            EstimatedDailyCaloriesKcal: null,
            AdjustmentKcal: null,
            Unit: null,
            IsGeneralEstimate: true,
            Disclaimer: null,
            ActionGuidance: "Complete profile.",
            TdeeCalculatedAtUtc: null);

        var goalFallback = policy.BuildRecommendations(meals, fallbackTarget, MealType.Lunch, null);
        Assert.Equal(smallerId, goalFallback.Items[0].MealId);
        Assert.Equal(largerId, goalFallback.Items[1].MealId);
    }
}
