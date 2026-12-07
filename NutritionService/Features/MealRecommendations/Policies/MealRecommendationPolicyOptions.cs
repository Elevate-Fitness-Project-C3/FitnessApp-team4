namespace NutritionService.Features.MealRecommendations.Policies;

public sealed class MealRecommendationPolicyOptions
{
    public const string SectionName = "MealRecommendationPolicy";

    public decimal BreakfastShare { get; init; } = 0.25m;

    public decimal LunchShare { get; init; } = 0.35m;

    public decimal DinnerShare { get; init; } = 0.30m;

    public decimal SnackShare { get; init; } = 0.10m;

    public int DefaultLimit { get; init; } = 20;

    public int MaxLimit { get; init; } = 50;

    public string SingleMealDisclaimer { get; init; } =
        "Each suggested meal represents a single meal option toward your estimated daily calorie target, not a full day's intake or a personalized medical meal plan.";
}
