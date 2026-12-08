namespace FitnessProfileService.Features.EnergyAssessment.GetMyEnergyAssessment;

public sealed record EnergyAssessmentDto(
    EnergyMetricDto Bmr,
    EnergyMetricDto Tdee)
{
    public bool IsEstimate => true;

    public string Formula => "Mifflin-St Jeor";

    public string Applicability =>
        "Applicable to adults aged 18-100 only.";

    public string Disclaimer =>
        "BMR and TDEE are estimates for general informational purposes, " +
        "not clinical or medical prescriptions.";
}


public sealed record EnergyMetricDto(
    decimal? Value,
    string Status,
    string Unit,
    string? UnavailableReason
);