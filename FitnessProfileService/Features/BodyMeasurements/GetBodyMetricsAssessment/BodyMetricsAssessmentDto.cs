namespace FitnessProfileService.Features.BodyMeasurements.GetBodyMetricsAssessment;

public sealed record BodyMetricsAssessmentDto(
    MetricAssessmentDto Bmi,
    MetricAssessmentDto WeightChangeKg
);

public sealed record MetricAssessmentDto(
    decimal? Value,
    string Status,
    string Unit
);