using System.Net;
using System.Net.Http.Json;
using TrainingService.Application.Common.Dtos;
using TrainingService.Application.Common.Interfaces;

namespace TrainingService.Infrastructure.Integrations.FitnessProfile;

public class FitnessProfileClient(HttpClient httpClient) : IFitnessProfileClient
{
    public async Task<FitnessProfileDto?> GetMyFitnessProfileAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            "api/fitness-profile/me",
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<FitnessProfileDto>(
            cancellationToken);
    }
}