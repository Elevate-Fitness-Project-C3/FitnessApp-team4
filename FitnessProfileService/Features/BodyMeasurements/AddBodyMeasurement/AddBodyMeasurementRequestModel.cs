namespace FitnessProfileService.Features.BodyMeasurements.AddBodyMeasurement;

public sealed record AddBodyMeasurementRequestModel(
    decimal HeightCm,
    decimal WeightKg
);
