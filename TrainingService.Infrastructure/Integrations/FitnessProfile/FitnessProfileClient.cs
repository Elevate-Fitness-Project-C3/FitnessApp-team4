using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using TrainingService.Application.Common.Dtos;
using TrainingService.Application.Common.Interfaces;

namespace TrainingService.Infrastructure.Integrations.FitnessProfile;

public class FitnessProfileClient(HttpClient httpClient) : IFitnessProfileClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<FitnessProfileDto?> GetMyFitnessProfileAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            "api/fitness-profile/recommendation-inputs", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<FitnessProfileDto>(
            JsonOptions, cancellationToken)
            ?? throw new JsonException("Fitness Profile returned an empty payload.");
    }
}
