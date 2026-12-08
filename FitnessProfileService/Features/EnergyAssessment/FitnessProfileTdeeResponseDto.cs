namespace FitnessProfileService.Features.EnergyAssessment;

public sealed record FitnessProfileTdeeResponseDto(
    bool IsAvailable,
    bool IsOutdated,
    decimal? Tdee,
    DateTime CalculatedAtUtc,
    string? UnavailableReason
);
