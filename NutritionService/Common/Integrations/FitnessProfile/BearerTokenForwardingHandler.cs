using System.Net.Http.Headers;

namespace NutritionService.Common.Integrations.FitnessProfile;

/// <summary>
/// Forwards the caller's incoming Bearer JWT token to internal downstream services
/// so user-scoped endpoints in FitnessProfileService can authenticate the same user.
/// </summary>
public sealed class BearerTokenForwardingHandler(IHttpContextAccessor httpContextAccessor)
    : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request.Headers.Authorization is null)
        {
            var rawHeader = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();

            if (!string.IsNullOrWhiteSpace(rawHeader) &&
                AuthenticationHeaderValue.TryParse(rawHeader, out var parsed) &&
                string.Equals(parsed.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(parsed.Parameter))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", parsed.Parameter);
            }
        }

        return base.SendAsync(request, cancellationToken);
    }
}
