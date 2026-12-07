namespace FitnessProfileService.Features.BodyMeasurements;

public sealed record BodyMeasurementDto(
    Guid Id,
    decimal HeightCm,
    decimal WeightKg,
    DateTimeOffset RecordedAt
);
