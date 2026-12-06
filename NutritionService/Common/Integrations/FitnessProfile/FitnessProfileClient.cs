using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace NutritionService.Common.Integrations.FitnessProfile;

/// <summary>
/// Typed HTTP client for retrieving the user's current TDEE assessment from FitnessProfileService.
/// Translates missing, incomplete, outdated, or failed responses into explicit states instead of
/// throwing unhandled 500s or fabricating fallback calorie numbers.
/// </summary>
public sealed class FitnessProfileClient(
    HttpClient httpClient,
    IOptions<FitnessProfileClientOptions> optionsAccessor,
    ILogger<FitnessProfileClient> logger,
    TimeProvider timeProvider)
    : IFitnessProfileClient
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly FitnessProfileClientOptions _options = optionsAccessor.Value;

    public async Task<FitnessProfileTdeeResultDto> GetCurrentTdeeAsync(CancellationToken cancellationToken)
    {
        var relativePath = _options.TdeeEndpointPath.TrimStart('/');

        try
        {
            using var response = await httpClient.GetAsync(relativePath, cancellationToken);

            if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.UnprocessableEntity)
            {
                return new FitnessProfileTdeeResultDto(
                    FitnessProfileTdeeStatus.ProfileIncomplete,
                    TdeeKcal: null,
                    CalculatedAtUtc: null,
                    Guidance: "Your fitness profile or TDEE assessment is not available yet. Please complete your Fitness Profile (weight, height, age, gender, and physical activity level).");
            }

            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden ||
                !response.IsSuccessStatusCode)
            {
                logger.LogWarning(
                    "FitnessProfileService TDEE request failed with HTTP {StatusCode}.",
                    (int)response.StatusCode);

                return ServiceUnavailable();
            }

            var payload = await response.Content.ReadFromJsonAsync<FitnessProfileTdeeApiPayload>(
                SerializerOptions,
                cancellationToken);

            var data = payload?.Data ?? payload;
            if (data is null)
            {
                logger.LogWarning("FitnessProfileService TDEE response body was empty.");
                return ServiceUnavailable();
            }

            return EvaluatePayload(data);
        }
        catch (TimeoutRejectedException ex)
        {
            logger.LogWarning(ex, "FitnessProfileService TDEE request timed out in the resilience pipeline.");
            return ServiceUnavailable();
        }
        catch (BrokenCircuitException ex)
        {
            logger.LogWarning(ex, "FitnessProfileService circuit breaker is open.");
            return ServiceUnavailable();
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("FitnessProfileService TDEE request timed out.");
            return ServiceUnavailable();
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or NotSupportedException)
        {
            logger.LogWarning(ex, "FitnessProfileService TDEE request failed due to transport or payload error.");
            return ServiceUnavailable();
        }
    }

    private FitnessProfileTdeeResultDto EvaluatePayload(FitnessProfileTdeeApiPayload data)
    {
        if (data.IsOutdated == true || IsStaleTimestamp(data.CalculatedAtUtc))
        {
            var missingTimestamp = !data.CalculatedAtUtc.HasValue && _options.RequireFreshnessTimestamp;
            var defaultGuidance = missingTimestamp
                ? "Your TDEE assessment freshness could not be verified because its calculation timestamp is missing. Please update your Fitness Profile to recalculate your current baseline."
                : "Your TDEE assessment is outdated. Please update your Fitness Profile inputs to recalculate your current baseline.";

            return new FitnessProfileTdeeResultDto(
                FitnessProfileTdeeStatus.Outdated,
                TdeeKcal: null,
                CalculatedAtUtc: data.CalculatedAtUtc,
                Guidance: !string.IsNullOrWhiteSpace(data.UnavailableReason)
                    ? data.UnavailableReason
                    : defaultGuidance);
        }

        if (data.IsAvailable == false || !data.Tdee.HasValue || data.Tdee.Value <= 0)
        {
            return new FitnessProfileTdeeResultDto(
                FitnessProfileTdeeStatus.ProfileIncomplete,
                TdeeKcal: null,
                CalculatedAtUtc: data.CalculatedAtUtc,
                Guidance: !string.IsNullOrWhiteSpace(data.UnavailableReason)
                    ? data.UnavailableReason
                    : "Your fitness profile is incomplete or TDEE cannot be calculated yet. Please complete your Fitness Profile.");
        }

        return new FitnessProfileTdeeResultDto(
            FitnessProfileTdeeStatus.Available,
            TdeeKcal: data.Tdee.Value,
            CalculatedAtUtc: data.CalculatedAtUtc,
            Guidance: null);
    }

    private bool IsStaleTimestamp(DateTime? calculatedAtUtc)
    {
        if (_options.MaxTdeeAgeDays <= 0)
        {
            return false;
        }

        if (!calculatedAtUtc.HasValue)
        {
            return _options.RequireFreshnessTimestamp;
        }

        var utcValue = calculatedAtUtc.Value.Kind == DateTimeKind.Utc
            ? calculatedAtUtc.Value
            : DateTime.SpecifyKind(calculatedAtUtc.Value, DateTimeKind.Utc);

        return timeProvider.GetUtcNow().UtcDateTime - utcValue > TimeSpan.FromDays(_options.MaxTdeeAgeDays);
    }

    private static FitnessProfileTdeeResultDto ServiceUnavailable() =>
        new(
            FitnessProfileTdeeStatus.ServiceUnavailable,
            TdeeKcal: null,
            CalculatedAtUtc: null,
            Guidance: "Fitness Profile Service is currently unavailable to provide your current TDEE. Please try again shortly or ensure your Fitness Profile is up to date.");
}
