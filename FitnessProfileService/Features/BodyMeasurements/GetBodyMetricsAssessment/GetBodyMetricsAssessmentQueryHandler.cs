using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.BodyMeasurements.GetBodyMetricsAssessment;

public sealed class GetBodyMetricsAssessmentQueryHandler : IRequestHandler<GetBodyMetricsAssessmentQuery, BodyMetricsAssessmentDto>
{

    private const string AvailableStatus = "Available";
    private const string UnavailableStatus = "Unavailable";

    private const string BmiUnit = "kg/m²";
    private const string WeightUnit = "kg";

    private const int PresentationPrecision = 2;

    private readonly IGenericRepository<BodyMeasurement> _bodyMeasurementRepository;

    private readonly ICurrentUserService _currentUserService;

    public GetBodyMetricsAssessmentQueryHandler(
        IGenericRepository<BodyMeasurement> bodyMeasurementRepository,
        ICurrentUserService currentUserService)
    {
        _bodyMeasurementRepository = bodyMeasurementRepository;
        _currentUserService = currentUserService;
    }

    public async Task<BodyMetricsAssessmentDto> Handle(GetBodyMetricsAssessmentQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        var measurements = await _bodyMeasurementRepository
            .GetQueryable()
            .Where(bm =>
                bm.FitnessProfile.UserId == userId &&
                bm.HeightCm >= 50m &&
                bm.HeightCm <= 250m &&
                bm.WeightKg >= 20m &&
                bm.WeightKg <= 300m)
            .OrderByDescending(bm => bm.RecordedAt)
            .ThenByDescending(bm => bm.Id)
            .Take(2)
            .Select(bm => new
            {
                bm.HeightCm,
                bm.WeightKg,
                DateOfBirth = bm.FitnessProfile.DateOfBirth
            })
            .ToListAsync(cancellationToken);

        if (measurements.Count == 0)
        {
            return CreateUnavailableAssessment();
        }

        var latestMeasurement = measurements[0];

        var age = CalculateAge(latestMeasurement.DateOfBirth);

        var isAdult = age >= 18;

        MetricAssessmentDto bmiResult;

        if (!isAdult)
        {
            bmiResult = new MetricAssessmentDto(
                null,
                UnavailableStatus,
                BmiUnit,
                "Adult BMI screening is not applicable to users under 18.");
        }
        else
        {
            var heightMeters = latestMeasurement.HeightCm / 100m;

            var bmi = latestMeasurement.WeightKg / (heightMeters * heightMeters);


            bmiResult = new MetricAssessmentDto(
               Math.Round(
                   bmi,
                   PresentationPrecision,
                   MidpointRounding.AwayFromZero),
               AvailableStatus,
               BmiUnit);
        }


        var weightChangeResult = measurements.Count < 2
            ? new MetricAssessmentDto(null, UnavailableStatus, WeightUnit)
            : new MetricAssessmentDto(
                Math.Round(
                    latestMeasurement.WeightKg - measurements[1].WeightKg,
                    PresentationPrecision,
                    MidpointRounding.AwayFromZero),
                AvailableStatus,
                WeightUnit);


        return new BodyMetricsAssessmentDto(
            bmiResult,
            weightChangeResult);
    }

    private static int CalculateAge(DateOnly dateOfBirth)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (dateOfBirth > today)
        {
            return -1;
        }

        var age = today.Year - dateOfBirth.Year;

        if (dateOfBirth > today.AddYears(-age))
        {
            age--;
        }

        return age;
    }

    private static BodyMetricsAssessmentDto CreateUnavailableAssessment()
    {
        return new BodyMetricsAssessmentDto(
            new MetricAssessmentDto(null, UnavailableStatus, BmiUnit),
            new MetricAssessmentDto(null, UnavailableStatus, WeightUnit));
    }
}
