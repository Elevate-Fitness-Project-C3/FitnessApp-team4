using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;

namespace TrainingService.Infrastructure.Integrations.FitnessProfile;

public class CurrentUserTokenHandler(
    IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var authorizationHeader =
            httpContextAccessor.HttpContext?
                .Request.Headers.Authorization.ToString();

        if (!string.IsNullOrWhiteSpace(authorizationHeader) &&
            AuthenticationHeaderValue.TryParse(
                authorizationHeader,
                out var authenticationHeader) &&
            string.Equals(authenticationHeader.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(authenticationHeader.Parameter))
        {
            request.Headers.Authorization = authenticationHeader;
        }

        return base.SendAsync(request, cancellationToken);
    }
}