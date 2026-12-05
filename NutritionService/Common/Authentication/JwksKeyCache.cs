using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace NutritionService.Common.Authentication;

public sealed class JwksKeyCache(
    IHttpClientFactory httpClientFactory,
    IOptions<JwtOptions> jwtOptions,
    ILogger<JwksKeyCache> logger)
{
    public const string HttpClientName = "IdentityJwks";

    private static readonly TimeSpan RefreshInterval = TimeSpan.FromHours(1);
    private static readonly TimeSpan MinRefreshOnUnknownKid = TimeSpan.FromSeconds(30);
    private const int MaxRetryAttempts = 3;

    private readonly SemaphoreSlim _lock = new(1, 1);
    private IReadOnlyList<SecurityKey> _keys = [];
    private DateTime _lastFetchUtc = DateTime.MinValue;

    public IEnumerable<SecurityKey> GetKeys(string? kid)
    {
        var keys = _keys;
        var now = DateTime.UtcNow;

        var isStale = now - _lastFetchUtc > RefreshInterval;
        var hasUnknownKid = !string.IsNullOrWhiteSpace(kid)
            && keys.All(k => k.KeyId != kid)
            && now - _lastFetchUtc > MinRefreshOnUnknownKid;

        if (keys.Count == 0 || isStale || hasUnknownKid)
        {
            Refresh();
            keys = _keys;
        }

        return keys;
    }

    private void Refresh()
    {
        _lock.Wait();
        try
        {
            var jwksUrl = jwtOptions.Value.JwksUrl;

            for (var attempt = 1; attempt <= MaxRetryAttempts; attempt++)
            {
                try
                {
                    using var client = httpClientFactory.CreateClient(HttpClientName);
                    var json = client.GetStringAsync(jwksUrl).GetAwaiter().GetResult();

                    _keys = new JsonWebKeySet(json).GetSigningKeys().ToList();
                    _lastFetchUtc = DateTime.UtcNow;
                    return;
                }
                catch (Exception ex) when (attempt < MaxRetryAttempts)
                {
                    logger.LogWarning(
                        ex,
                        "Failed to fetch JWKS from Identity service on attempt {Attempt} of {MaxAttempts}. Retrying.",
                        attempt,
                        MaxRetryAttempts);

                    Thread.Sleep(TimeSpan.FromMilliseconds(200 * attempt));
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to refresh JWKS from Identity service. Continuing with cached keys if available.");
            _lastFetchUtc = DateTime.UtcNow;
        }
        finally
        {
            _lock.Release();
        }
    }
}
