using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Common.Exceptions;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Domain.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.EnergyAssessment.GetMyEnergyAssessment;

public class GetMyEnergyAssessmentQueryHandler : IRequestHandler<GetMyEnergyAssessmentQuery, EnergyAssessmentDto>
{
    private const string Available = "Available";
    private const string Unavailable = "Unavailable";
    private const string Unit = "kcal/day";


    private readonly IGenericRepository<FitnessProfile>
        _fitnessProfileRepository;

    private readonly ICurrentUserService _currentUserService;

    public GetMyEnergyAssessmentQueryHandler(
        IGenericRepository<FitnessProfile> fitnessProfileRepository,
        ICurrentUserService currentUserService)
    {
        _fitnessProfileRepository = fitnessProfileRepository;
        _currentUserService = currentUserService;
    }

    public async Task<EnergyAssessmentDto> Handle(GetMyEnergyAssessmentQuery request, CancellationToken cancellationToken)
    {

        var userId = _currentUserService.UserId;

        var profile = await _fitnessProfileRepository
            .GetQueryable()
            .AsNoTracking()
            .Where(fp => fp.UserId == userId)
            .Select(fp => new
            {
                fp.Gender,
                fp.DateOfBirth,
                fp.PhysicalActivityLevel,
                fp.IsOnboardingComplete,
                LatestMeasurement = fp.BodyMeasurements
                    .Where(bm =>
                        bm.HeightCm >= 50 &&
                        bm.HeightCm <= 250 &&
                        bm.WeightKg >= 20 &&
                        bm.WeightKg <= 300)
                    .OrderByDescending(bm => bm.RecordedAt)
                    .ThenByDescending(bm => bm.Id)
                    .Select(bm => new
                    {
                        bm.HeightCm,
                        bm.WeightKg
                    })
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);


        if (profile is null)
        {
            throw new NotFoundException("Fitness profile was not found.");
        }


        if (!profile.IsOnboardingComplete)
        {
            return CreateUnavailableAssessment(
                "Fitness onboarding has not been completed.");
        }

        if (profile.LatestMeasurement is null)
        {
            return CreateUnavailableAssessment(
                "No valid body measurement is available.");
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var age = today.Year - profile.DateOfBirth.Year;

        if (profile.DateOfBirth > today.AddYears(-age))
        {
            age--;
        }

        if (age < 18 || age > 100)
        {
            return CreateUnavailableAssessment(
                "BMR and TDEE calculations are only supported for age 18-100.");
        }

        if (!Enum.IsDefined(profile.Gender))
        {
            return CreateUnavailableAssessment(
                "The recorded gender is not supported for BMR calculation.");
        }

        decimal bmr;

        try
        {
            bmr = FitnessEnergyCalculator.CalculateBmr(
                profile.Gender,
                profile.LatestMeasurement.WeightKg,
                profile.LatestMeasurement.HeightCm,
                age);

        }
        catch (ArgumentOutOfRangeException)
        {
            return CreateUnavailableAssessment(
                "The available profile inputs are invalid for BMR calculation.");
        }

        if (bmr <= 0)
        {
            return CreateUnavailableAssessment(
                "BMR cannot be calculated from the available inputs.");
        }

        var bmrMetric = CreateAvailableMetric(
            Math.Round(bmr, 0, MidpointRounding.AwayFromZero));


        if (!Enum.IsDefined(profile.PhysicalActivityLevel))
        {
            return new EnergyAssessmentDto(
                bmrMetric,
                CreateUnavailableMetric(
                    "The recorded physical activity level is not supported."));
        }

        decimal tdee;

        try
        {
            tdee = FitnessEnergyCalculator.CalculateTdee(
               bmr,
               profile.PhysicalActivityLevel);
        }
        catch (ArgumentOutOfRangeException)
        {
            return new EnergyAssessmentDto(
                bmrMetric,
                CreateUnavailableMetric(
                    "TDEE cannot be calculated from the available inputs."));
        }


        var tdeeMetric = CreateAvailableMetric(
            Math.Round(tdee, 0, MidpointRounding.AwayFromZero));


        return new EnergyAssessmentDto(bmrMetric, tdeeMetric);
    }

    private static EnergyAssessmentDto CreateUnavailableAssessment(string reason)
    {
        return new EnergyAssessmentDto(
            CreateUnavailableMetric(reason),
            CreateUnavailableMetric(reason));
    }

    private static EnergyMetricDto CreateAvailableMetric(decimal value)
    {
        return new EnergyMetricDto(value, Available, Unit, null);
    }

    private static EnergyMetricDto CreateUnavailableMetric(string reason)
    {
        return new EnergyMetricDto(null, Unavailable, Unit, reason);
    }
}
