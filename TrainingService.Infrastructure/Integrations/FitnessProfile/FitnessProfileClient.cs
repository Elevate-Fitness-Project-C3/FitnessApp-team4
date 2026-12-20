using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Polly.CircuitBreaker;
using Polly.Timeout;
using TrainingService.Application.Common.Dtos;
using TrainingService.Application.Common.Exceptions;
using TrainingService.Application.Common.Interfaces;

namespace TrainingService.Infrastructure.Integrations.FitnessProfile;

public class FitnessProfileClient(
    HttpClient httpClient,
    ILogger<FitnessProfileClient> logger) : IFitnessProfileClient
{
    private const string RecommendationInputsPath = "api/fitness-profile/recommendation-inputs";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<FitnessProfileDto?> GetMyFitnessProfileAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await httpClient.GetAsync(
                RecommendationInputsPath,
                cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<FitnessProfileDto>(
                JsonOptions,
                cancellationToken)
                ?? throw new JsonException("Fitness Profile returned an empty payload.");
        }
        catch (BrokenCircuitException ex)
        {
            logger.LogWarning(
                ex,
                "Circuit breaker is open for FitnessProfileService endpoint {Endpoint}.",
                RecommendationInputsPath);

            throw new ExternalServiceUnavailableException(
                "Fitness Profile Service is temporarily unavailable.",
                ex);
        }
        catch (TimeoutRejectedException ex)
        {
            logger.LogWarning(
                ex,
                "Request to FitnessProfileService endpoint {Endpoint} timed out.",
                RecommendationInputsPath);

            throw new ExternalServiceTimeoutException(
                "Fitness Profile Service request timed out.",
                ex);
        }
    }
}
