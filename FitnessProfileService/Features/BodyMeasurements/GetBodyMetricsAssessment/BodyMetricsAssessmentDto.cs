namespace FitnessProfileService.Features.BodyMeasurements.GetBodyMetricsAssessment;

public sealed record BodyMetricsAssessmentDto(
    MetricAssessmentDto Bmi,
    MetricAssessmentDto WeightChangeKg)
{
    public bool IsBmiEstimate => true;

    public string BmiApplicability =>
        "Adult BMI screening is applicable to users aged 18 and older.";

    public string BmiDisclaimer =>
        "BMI is an adult screening estimate, not a diagnosis or a measure of body fat or training experience.";
}

public sealed record MetricAssessmentDto(
    decimal? Value,
    string Status,
    string Unit,
    string? UnavailableReason = null
);
