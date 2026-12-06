namespace NutritionService.Common.Integrations.FitnessProfile;

public sealed record FitnessProfileTdeeResultDto(
    FitnessProfileTdeeStatus Status,
    decimal? TdeeKcal,
    DateTime? CalculatedAtUtc,
    string? Guidance);
