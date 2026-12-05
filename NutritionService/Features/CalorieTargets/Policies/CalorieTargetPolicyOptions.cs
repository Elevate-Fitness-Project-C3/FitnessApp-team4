namespace NutritionService.Features.CalorieTargets.Policies;

public sealed class CalorieTargetPolicyOptions
{
    public const string SectionName = "CalorieTargetPolicy";

    public int GradualLossDeficitKcal { get; init; } = 300;

    public int GradualGainSurplusKcal { get; init; } = 300;

    public int MinimumSafeCaloriesKcal { get; init; } = 1200;

    public string Unit { get; init; } = "kcal/day";

    public string Disclaimer { get; init; } =
        "This is a general daily calorie estimate based on your TDEE and nutrition goal, not a personalized medical or clinical nutrition prescription.";
}
