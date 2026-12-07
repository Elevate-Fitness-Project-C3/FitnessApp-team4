using System.Net;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NutritionService.Common.Extensions;
using NutritionService.Common.Integrations.FitnessProfile;
using NutritionService.Features.CalorieTargets.Policies;
using Polly.CircuitBreaker;
using Polly.Timeout;
using Xunit;

namespace NutritionService.Tests.Features.CalorieTargets;

public sealed class FitnessProfileClientTests
{
    private static readonly DateTimeOffset FixedNow = new(2026, 12, 5, 19, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task GetCurrentTdeeAsync_FlatAvailablePayload_ReturnsAvailable()
    {
        var json = """{"isAvailable":true,"isOutdated":false,"tdee":2635.5,"calculatedAtUtc":"2026-12-05T18:00:00Z"}""";
        var client = CreateClient(_ => JsonResponse(HttpStatusCode.OK, json));

        var result = await client.GetCurrentTdeeAsync(CancellationToken.None);

        Assert.Equal(FitnessProfileTdeeStatus.Available, result.Status);
        Assert.Equal(2635.5m, result.TdeeKcal);
        Assert.Null(result.Guidance);
    }

    [Fact]
    public async Task GetCurrentTdeeAsync_WrappedDataPayload_ReturnsAvailable()
    {
        var json = """{"data":{"isAvailable":true,"tdee":2400,"calculatedAtUtc":"2026-12-05T18:30:00Z"}}""";
        var client = CreateClient(_ => JsonResponse(HttpStatusCode.OK, json));

        var result = await client.GetCurrentTdeeAsync(CancellationToken.None);

        Assert.Equal(FitnessProfileTdeeStatus.Available, result.Status);
        Assert.Equal(2400m, result.TdeeKcal);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.UnprocessableEntity)]
    public async Task GetCurrentTdeeAsync_ProfileNotFoundOrUnprocessable_ReturnsProfileIncomplete(HttpStatusCode statusCode)
    {
        var client = CreateClient(_ => new HttpResponseMessage(statusCode));

        var result = await client.GetCurrentTdeeAsync(CancellationToken.None);

        Assert.Equal(FitnessProfileTdeeStatus.ProfileIncomplete, result.Status);
        Assert.Null(result.TdeeKcal);
        Assert.False(string.IsNullOrWhiteSpace(result.Guidance));
    }

    [Fact]
    public async Task GetCurrentTdeeAsync_ExplicitOutdatedFlag_ReturnsOutdated()
    {
        var json = """{"isAvailable":true,"isOutdated":true,"tdee":2500,"calculatedAtUtc":"2026-12-05T18:00:00Z"}""";
        var client = CreateClient(_ => JsonResponse(HttpStatusCode.OK, json));

        var result = await client.GetCurrentTdeeAsync(CancellationToken.None);

        Assert.Equal(FitnessProfileTdeeStatus.Outdated, result.Status);
        Assert.Null(result.TdeeKcal);
    }

    [Fact]
    public async Task GetCurrentTdeeAsync_TimestampOlderThanMaxAge_ReturnsOutdated()
    {
        var staleTimestamp = FixedNow.UtcDateTime.AddDays(-31).ToString("O");
        var json = $$"""{"isAvailable":true,"isOutdated":false,"tdee":2500,"calculatedAtUtc":"{{staleTimestamp}}"}""";
        var client = CreateClient(_ => JsonResponse(HttpStatusCode.OK, json), maxTdeeAgeDays: 30);

        var result = await client.GetCurrentTdeeAsync(CancellationToken.None);

        Assert.Equal(FitnessProfileTdeeStatus.Outdated, result.Status);
        Assert.Null(result.TdeeKcal);
    }

    [Fact]
    public async Task GetCurrentTdeeAsync_Http503_ReturnsServiceUnavailableWithoutThrowing()
    {
        var client = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

        var result = await client.GetCurrentTdeeAsync(CancellationToken.None);

        Assert.Equal(FitnessProfileTdeeStatus.ServiceUnavailable, result.Status);
        Assert.Null(result.TdeeKcal);
    }

    [Fact]
    public async Task GetCurrentTdeeAsync_TimeoutRejectedException_ReturnsServiceUnavailable()
    {
        var client = CreateClient(_ => throw new TimeoutRejectedException("Polly timeout"));

        var result = await client.GetCurrentTdeeAsync(CancellationToken.None);

        Assert.Equal(FitnessProfileTdeeStatus.ServiceUnavailable, result.Status);
        Assert.Null(result.TdeeKcal);
    }

    [Fact]
    public async Task GetCurrentTdeeAsync_BrokenCircuitException_ReturnsServiceUnavailable()
    {
        var client = CreateClient(_ => throw new BrokenCircuitException("Circuit open"));

        var result = await client.GetCurrentTdeeAsync(CancellationToken.None);

        Assert.Equal(FitnessProfileTdeeStatus.ServiceUnavailable, result.Status);
        Assert.Null(result.TdeeKcal);
    }

    [Fact]
    public async Task GetCurrentTdeeAsync_CallerRequestedCancellation_PropagatesOperationCanceledException()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var client = CreateClient(_ => throw new OperationCanceledException(cts.Token));

        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            client.GetCurrentTdeeAsync(cts.Token));
    }

    [Fact]
    public async Task GetCurrentTdeeAsync_MissingTimestampWhenRequired_ReturnsOutdated()
    {
        var json = """{"isAvailable":true,"isOutdated":false,"tdee":2500}""";
        var client = CreateClient(_ => JsonResponse(HttpStatusCode.OK, json), requireFreshnessTimestamp: true);

        var result = await client.GetCurrentTdeeAsync(CancellationToken.None);

        Assert.Equal(FitnessProfileTdeeStatus.Outdated, result.Status);
        Assert.Null(result.TdeeKcal);
        Assert.Contains("timestamp", result.Guidance, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetCurrentTdeeAsync_MissingTimestampWhenNotRequired_ReturnsAvailable()
    {
        var json = """{"isAvailable":true,"isOutdated":false,"tdee":2500}""";
        var client = CreateClient(_ => JsonResponse(HttpStatusCode.OK, json), requireFreshnessTimestamp: false);

        var result = await client.GetCurrentTdeeAsync(CancellationToken.None);

        Assert.Equal(FitnessProfileTdeeStatus.Available, result.Status);
        Assert.Equal(2500m, result.TdeeKcal);
    }

    [Fact]
    public async Task GetCurrentTdeeAsync_TimeoutOrNetworkFailure_ReturnsServiceUnavailableWithoutFallbackNumber()
    {
        var client = CreateClient(_ => throw new TaskCanceledException("Simulated timeout"));

        var result = await client.GetCurrentTdeeAsync(CancellationToken.None);

        Assert.Equal(FitnessProfileTdeeStatus.ServiceUnavailable, result.Status);
        Assert.Null(result.TdeeKcal);
    }

    [Fact]
    public async Task BearerTokenForwardingHandler_CopiesIncomingBearerHeader()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Authorization = "Bearer test-jwt-token";
        var accessor = new HttpContextAccessor { HttpContext = httpContext };

        string? capturedScheme = null;
        string? capturedParam = null;

        var inner = new StubHttpMessageHandler(req =>
        {
            capturedScheme = req.Headers.Authorization?.Scheme;
            capturedParam = req.Headers.Authorization?.Parameter;
            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        var forwardingHandler = new BearerTokenForwardingHandler(accessor)
        {
            InnerHandler = inner
        };

        using var httpClient = new HttpClient(forwardingHandler)
        {
            BaseAddress = new Uri("http://fitness-profile-service:8080/")
        };

        await httpClient.GetAsync("api/fitness-profile/assessment/tdee");

        Assert.Equal("Bearer", capturedScheme);
        Assert.Equal("test-jwt-token", capturedParam);
    }

    [Fact]
    public void AddCalorieTargetServices_WithValidConfiguration_ResolvesResilientClientAndPolicy()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["FitnessProfile:BaseUrl"] = "http://fitness-profile-service:8080",
                ["FitnessProfile:TdeeEndpointPath"] = "/api/fitness-profile/assessment/tdee",
                ["FitnessProfile:TimeoutSeconds"] = "5",
                ["FitnessProfile:RetryCount"] = "2",
                ["FitnessProfile:MaxTdeeAgeDays"] = "30",
                ["CalorieTargetPolicy:GradualLossDeficitKcal"] = "300",
                ["CalorieTargetPolicy:GradualGainSurplusKcal"] = "300",
                ["CalorieTargetPolicy:MinimumSafeCaloriesKcal"] = "1200",
                ["CalorieTargetPolicy:Unit"] = "kcal/day",
                ["CalorieTargetPolicy:Disclaimer"] = "General estimate only."
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddHttpContextAccessor();
        services.AddCalorieTargetServices(config);

        using var provider = services.BuildServiceProvider();

        var client = provider.GetRequiredService<IFitnessProfileClient>();
        var policy = provider.GetRequiredService<ICalorieTargetPolicy>();
        var clientOptions = provider.GetRequiredService<IOptions<FitnessProfileClientOptions>>().Value;
        var policyOptions = provider.GetRequiredService<IOptions<CalorieTargetPolicyOptions>>().Value;

        Assert.NotNull(client);
        Assert.NotNull(policy);
        Assert.Equal(5, clientOptions.TimeoutSeconds);
        Assert.Equal(300, policyOptions.GradualLossDeficitKcal);
    }

    private static FitnessProfileClient CreateClient(
        Func<HttpRequestMessage, HttpResponseMessage> responder,
        int maxTdeeAgeDays = 30,
        bool requireFreshnessTimestamp = true)
    {
        var httpClient = new HttpClient(new StubHttpMessageHandler(responder))
        {
            BaseAddress = new Uri("http://fitness-profile-service:8080/")
        };

        var options = Options.Create(new FitnessProfileClientOptions
        {
            BaseUrl = "http://fitness-profile-service:8080",
            TdeeEndpointPath = "/api/fitness-profile/assessment/tdee",
            MaxTdeeAgeDays = maxTdeeAgeDays,
            RequireFreshnessTimestamp = requireFreshnessTimestamp
        });

        return new FitnessProfileClient(
            httpClient,
            options,
            NullLogger<FitnessProfileClient>.Instance,
            new FixedTimeProvider(FixedNow));
    }

    private static HttpResponseMessage JsonResponse(HttpStatusCode statusCode, string json) =>
        new(statusCode)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
