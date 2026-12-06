namespace NutritionService.Common.Integrations.FitnessProfile;

public sealed class FitnessProfileClientOptions
{
    public const string SectionName = "FitnessProfile";

    public string BaseUrl { get; init; } = "http://fitness-profile-service:8080";

    public string TdeeEndpointPath { get; init; } = "/api/fitness-profile/assessment/tdee";

    public int TimeoutSeconds { get; init; } = 5;

    public int RetryCount { get; init; } = 2;

    public int MaxTdeeAgeDays { get; init; } = 30;

    public bool RequireFreshnessTimestamp { get; init; } = true;
}
