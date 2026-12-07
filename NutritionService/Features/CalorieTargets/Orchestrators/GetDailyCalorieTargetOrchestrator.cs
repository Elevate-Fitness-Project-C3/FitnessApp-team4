using MediatR;
using NutritionService.Common.Integrations.FitnessProfile;
using NutritionService.Common.Responses;
using NutritionService.Enums;
using NutritionService.Features.CalorieTargets.Dtos;
using NutritionService.Features.CalorieTargets.Policies;
using NutritionService.Features.NutritionPreferences.Queries;

namespace NutritionService.Features.CalorieTargets.Orchestrators;

public sealed record GetDailyCalorieTargetRequest
    : IRequest<RequestResponse<DailyCalorieTargetDto>>;

/// <summary>
/// Application Orchestrator coordinating the local NutritionPreference query (NT-01),
/// synchronous TDEE retrieval from FitnessProfileService (FP-06), and the configurable
/// calorie target policy without accessing any Repository directly.
/// </summary>
public sealed class GetDailyCalorieTargetOrchestrator(
    IMediator mediator,
    IFitnessProfileClient fitnessProfileClient,
    ICalorieTargetPolicy calorieTargetPolicy)
    : IRequestHandler<GetDailyCalorieTargetRequest, RequestResponse<DailyCalorieTargetDto>>
{
    public async Task<RequestResponse<DailyCalorieTargetDto>> Handle(
        GetDailyCalorieTargetRequest request,
        CancellationToken cancellationToken)
    {
        var preferenceResponse = await mediator.Send(
            new GetMyNutritionPreferenceQuery(),
            cancellationToken);

        if (!preferenceResponse.Success || preferenceResponse.Data is null)
        {
            return RequestResponse<DailyCalorieTargetDto>.Fail(
                preferenceResponse.Message ?? "Unable to retrieve nutrition preference.",
                preferenceResponse.ErrorType);
        }

        var preference = preferenceResponse.Data;
        if (!preference.HasPreference || !preference.Goal.HasValue)
        {
            var prompt = preference.Prompt ?? GetMyNutritionPreferenceQueryHandler.MissingPreferencePrompt;
            var unavailableDto = new DailyCalorieTargetDto(
                Status: CalorieTargetStatus.Unavailable,
                UnavailableReason: CalorieTargetUnavailableReason.NutritionGoalNotSet,
                Goal: null,
                BaselineTdeeKcal: null,
                EstimatedDailyCaloriesKcal: null,
                AdjustmentKcal: null,
                Unit: null,
                IsGeneralEstimate: true,
                Disclaimer: null,
                ActionGuidance: prompt,
                TdeeCalculatedAtUtc: null);

            return RequestResponse<DailyCalorieTargetDto>.Ok(unavailableDto, prompt);
        }

        var tdeeResult = await fitnessProfileClient.GetCurrentTdeeAsync(cancellationToken);

        if (tdeeResult.Status != FitnessProfileTdeeStatus.Available || !tdeeResult.TdeeKcal.HasValue)
        {
            var reason = MapUnavailableReason(tdeeResult.Status);
            var guidance = tdeeResult.Guidance ??
                "Your current TDEE is unavailable. Please complete or update your Fitness Profile.";

            var unavailableDto = new DailyCalorieTargetDto(
                Status: CalorieTargetStatus.Unavailable,
                UnavailableReason: reason,
                Goal: preference.Goal,
                BaselineTdeeKcal: null,
                EstimatedDailyCaloriesKcal: null,
                AdjustmentKcal: null,
                Unit: null,
                IsGeneralEstimate: true,
                Disclaimer: null,
                ActionGuidance: guidance,
                TdeeCalculatedAtUtc: tdeeResult.CalculatedAtUtc);

            return RequestResponse<DailyCalorieTargetDto>.Ok(unavailableDto, guidance);
        }

        var calculation = calorieTargetPolicy.Calculate(
            preference.Goal.Value,
            tdeeResult.TdeeKcal.Value);

        if (!calculation.IsCalculable || !calculation.EstimatedDailyCaloriesKcal.HasValue)
        {
            var policyGuidance = calculation.UnavailableGuidance ??
                "A daily calorie target cannot be calculated safely within the configured policy bounds.";

            var unavailableDto = new DailyCalorieTargetDto(
                Status: CalorieTargetStatus.Unavailable,
                UnavailableReason: CalorieTargetUnavailableReason.BelowMinimumSafeCalories,
                Goal: calculation.Goal,
                BaselineTdeeKcal: calculation.BaselineTdeeKcal,
                EstimatedDailyCaloriesKcal: null,
                AdjustmentKcal: null,
                Unit: calculation.Unit,
                IsGeneralEstimate: calculation.IsGeneralEstimate,
                Disclaimer: calculation.Disclaimer,
                ActionGuidance: policyGuidance,
                TdeeCalculatedAtUtc: tdeeResult.CalculatedAtUtc);

            return RequestResponse<DailyCalorieTargetDto>.Ok(unavailableDto, policyGuidance);
        }

        var estimatedDto = new DailyCalorieTargetDto(
            Status: CalorieTargetStatus.Estimated,
            UnavailableReason: CalorieTargetUnavailableReason.None,
            Goal: calculation.Goal,
            BaselineTdeeKcal: calculation.BaselineTdeeKcal,
            EstimatedDailyCaloriesKcal: calculation.EstimatedDailyCaloriesKcal,
            AdjustmentKcal: calculation.AdjustmentKcal,
            Unit: calculation.Unit,
            IsGeneralEstimate: calculation.IsGeneralEstimate,
            Disclaimer: calculation.Disclaimer,
            ActionGuidance: null,
            TdeeCalculatedAtUtc: tdeeResult.CalculatedAtUtc);

        return RequestResponse<DailyCalorieTargetDto>.Ok(
            estimatedDto,
            "Estimated daily calorie target calculated successfully.");
    }

    private static CalorieTargetUnavailableReason MapUnavailableReason(FitnessProfileTdeeStatus status) =>
        status switch
        {
            FitnessProfileTdeeStatus.ProfileIncomplete => CalorieTargetUnavailableReason.ProfileIncomplete,
            FitnessProfileTdeeStatus.Outdated => CalorieTargetUnavailableReason.TdeeOutdated,
            FitnessProfileTdeeStatus.ServiceUnavailable => CalorieTargetUnavailableReason.FitnessProfileServiceUnavailable,
            _ => CalorieTargetUnavailableReason.TdeeUnavailable
        };
}
