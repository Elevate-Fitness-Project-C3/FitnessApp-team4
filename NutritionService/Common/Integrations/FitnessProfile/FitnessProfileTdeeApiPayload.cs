namespace NutritionService.Common.Integrations.FitnessProfile;

public sealed record FitnessProfileTdeeApiPayload
{
    public bool? IsAvailable { get; init; }

    public bool? IsOutdated { get; init; }

    public decimal? Tdee { get; init; }

    public DateTime? CalculatedAtUtc { get; init; }

    public string? UnavailableReason { get; init; }

    public FitnessProfileTdeeApiPayload? Data { get; init; }
}
