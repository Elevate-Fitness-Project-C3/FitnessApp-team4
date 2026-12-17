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
        if (request.Headers.Authorization is null)
        {
            var authorizationHeaders =
                httpContextAccessor.HttpContext?.Request.Headers.Authorization;

            if (authorizationHeaders is { Count: 1 } headers &&
                AuthenticationHeaderValue.TryParse(
                    headers[0],
                    out var authenticationHeader) &&
                string.Equals(authenticationHeader.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(authenticationHeader.Parameter))
            {
                request.Headers.Authorization = authenticationHeader;
            }
        }

        return base.SendAsync(request, cancellationToken);
    }
}