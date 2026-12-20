using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Timeout;
using TrainingService.Application.Common.Dtos;
using TrainingService.Application.Common.Enums;
using TrainingService.Application.Common.Exceptions;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Infrastructure;
using TrainingService.Infrastructure.Integrations.FitnessProfile;
using Xunit;

namespace TrainingService.Tests.Unit;

[Trait("Category", "Unit")]
public sealed class FitnessProfileClientUnitTests
{
    private const string ValidReadyJson = """
        {
          "status": "Ready",
          "primaryGoal": "LoseWeight",
          "trainingExperienceLevel": "Intermediate",
          "availableDaysPerWeek": 4
        }
        """;

    [Fact]
    public async Task GetMyFitnessProfileAsync_ValidResponse_ForwardsBearerTokenAndDeserializesDto()
    {
        var handler = new StubHttpMessageHandler((_, _) => Task.FromResult(
            JsonResponse(HttpStatusCode.OK, ValidReadyJson)));

        using var provider = BuildServiceProvider(
            handler,
            configureHttpContext: ctx => ctx.Request.Headers.Authorization = "Bearer valid-user-jwt");

        var client = provider.GetRequiredService<IFitnessProfileClient>();

        var result = await client.GetMyFitnessProfileAsync();

        Assert.NotNull(result);
        Assert.Equal(RecommendationProfileStatus.Ready, result!.Status);
        Assert.Equal(FitnessProfileGoal.LoseWeight, result.PrimaryGoal);
        Assert.Equal(FitnessProfileExperienceLevel.Intermediate, result.TrainingExperienceLevel);
        Assert.Equal(4, result.AvailableDaysPerWeek);

        Assert.Equal(1, handler.CallCount);
        Assert.Equal(
            "http://fitness-profile-service:8080/api/fitness-profile/recommendation-inputs",
            handler.CapturedRequests[0].RequestUri?.ToString());
        Assert.Equal("Bearer", handler.CapturedRequests[0].Authorization?.Scheme);
        Assert.Equal("valid-user-jwt", handler.CapturedRequests[0].Authorization?.Parameter);
    }

    [Fact]
    public async Task GetMyFitnessProfileAsync_NotFound_ReturnsNullWithoutRetrying()
    {
        var handler = new StubHttpMessageHandler((_, _) => Task.FromResult(
            new HttpResponseMessage(HttpStatusCode.NotFound)));

        using var provider = BuildServiceProvider(
            handler,
            configureHttpContext: ctx => ctx.Request.Headers.Authorization = "Bearer valid-user-jwt");

        var client = provider.GetRequiredService<IFitnessProfileClient>();

        var result = await client.GetMyFitnessProfileAsync();

        Assert.Null(result);
        Assert.Equal(1, handler.CallCount);
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.Forbidden)]
    public async Task GetMyFitnessProfileAsync_AuthErrors_ThrowHttpRequestExceptionWithoutRetrying(
        HttpStatusCode statusCode)
    {
        var handler = new StubHttpMessageHandler((_, _) => Task.FromResult(
            new HttpResponseMessage(statusCode)));

        using var provider = BuildServiceProvider(
            handler,
            configureHttpContext: ctx => ctx.Request.Headers.Authorization = "Bearer expired-jwt");

        var client = provider.GetRequiredService<IFitnessProfileClient>();

        var ex = await Assert.ThrowsAsync<HttpRequestException>(() =>
            client.GetMyFitnessProfileAsync());

        Assert.Equal(statusCode, ex.StatusCode);
        Assert.Equal(1, handler.CallCount);
    }

    [Fact]
    public async Task GetMyFitnessProfileAsync_TransientServerErrors_RetriesAndPreservesBearerToken()
    {
        var attempt = 0;
        var handler = new StubHttpMessageHandler((_, _) =>
        {
            attempt++;
            return Task.FromResult(attempt switch
            {
                1 => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
                2 => new HttpResponseMessage(HttpStatusCode.InternalServerError),
                _ => JsonResponse(HttpStatusCode.OK, ValidReadyJson)
            });
        });

        using var provider = BuildServiceProvider(
            handler,
            configureHttpContext: ctx => ctx.Request.Headers.Authorization = "Bearer retry-jwt",
            fastResilienceTimings: true);

        var client = provider.GetRequiredService<IFitnessProfileClient>();

        var result = await client.GetMyFitnessProfileAsync();

        Assert.NotNull(result);
        Assert.Equal(RecommendationProfileStatus.Ready, result!.Status);
        Assert.Equal(3, handler.CallCount);
        Assert.All(handler.CapturedRequests, captured =>
        {
            Assert.Equal("Bearer", captured.Authorization?.Scheme);
            Assert.Equal("retry-jwt", captured.Authorization?.Parameter);
        });
    }

    [Fact]
    public async Task GetMyFitnessProfileAsync_PersistentServerError_ExhaustsThreeRetriesAndThrows()
    {
        var handler = new StubHttpMessageHandler((_, _) => Task.FromResult(
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));

        using var provider = BuildServiceProvider(
            handler,
            configureHttpContext: ctx => ctx.Request.Headers.Authorization = "Bearer user-jwt",
            fastResilienceTimings: true);

        var client = provider.GetRequiredService<IFitnessProfileClient>();

        var ex = await Assert.ThrowsAsync<HttpRequestException>(() =>
            client.GetMyFitnessProfileAsync());

        Assert.Equal(HttpStatusCode.ServiceUnavailable, ex.StatusCode);
        // 1 initial attempt + 3 retries = 4 total calls.
        Assert.Equal(4, handler.CallCount);
    }

    [Fact]
    public async Task GetMyFitnessProfileAsync_DownstreamTimeout_ThrowsExternalServiceTimeoutExceptionNotCancellation()
    {
        var handler = new StubHttpMessageHandler(async (_, ct) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(5), ct);
            return JsonResponse(HttpStatusCode.OK, ValidReadyJson);
        });

        using var provider = BuildServiceProvider(
            handler,
            configureHttpContext: ctx => ctx.Request.Headers.Authorization = "Bearer user-jwt",
            fastResilienceTimings: true,
            configureResilience: options =>
            {
                options.Retry.MaxRetryAttempts = 1;
                options.AttemptTimeout.Timeout = TimeSpan.FromMilliseconds(80);
                options.TotalRequestTimeout.Timeout = TimeSpan.FromMilliseconds(250);
            });

        var client = provider.GetRequiredService<IFitnessProfileClient>();

        var ex = await Assert.ThrowsAsync<ExternalServiceTimeoutException>(() =>
            client.GetMyFitnessProfileAsync());

        Assert.IsType<TimeoutRejectedException>(ex.InnerException);
        Assert.IsNotType<OperationCanceledException>(ex);
    }

    [Fact]
    public async Task GetMyFitnessProfileAsync_CallerCanceled_ThrowsOperationCanceledExceptionNotTimeout()
    {
        using var callerCts = new CancellationTokenSource();

        var handler = new StubHttpMessageHandler(async (_, ct) =>
        {
            callerCts.Cancel();
            await Task.Delay(TimeSpan.FromSeconds(5), ct);
            return JsonResponse(HttpStatusCode.OK, ValidReadyJson);
        });

        using var provider = BuildServiceProvider(
            handler,
            configureHttpContext: ctx => ctx.Request.Headers.Authorization = "Bearer user-jwt",
            fastResilienceTimings: true);

        var client = provider.GetRequiredService<IFitnessProfileClient>();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            client.GetMyFitnessProfileAsync(callerCts.Token));
    }

    [Fact]
    public async Task GetMyFitnessProfileAsync_CircuitBreakerOpens_ThrowsExternalServiceUnavailableExceptionWithoutCallingDownstream()
    {
        var handler = new StubHttpMessageHandler((_, _) => Task.FromResult(
            new HttpResponseMessage(HttpStatusCode.InternalServerError)));

        using var provider = BuildServiceProvider(
            handler,
            configureHttpContext: ctx => ctx.Request.Headers.Authorization = "Bearer user-jwt",
            fastResilienceTimings: true,
            configureResilience: options =>
            {
                options.Retry.MaxRetryAttempts = 1;
                options.Retry.Delay = TimeSpan.FromMilliseconds(5);
                options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(10);
                options.CircuitBreaker.MinimumThroughput = 2;
                options.CircuitBreaker.FailureRatio = 0.5;
                options.CircuitBreaker.BreakDuration = TimeSpan.FromSeconds(30);
            });

        var client = provider.GetRequiredService<IFitnessProfileClient>();

        // First call triggers 2 failing attempts (initial + 1 retry), meeting MinimumThroughput = 2 and opening the circuit.
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetMyFitnessProfileAsync());
        var callsBeforeOpen = handler.CallCount;
        Assert.True(callsBeforeOpen >= 2);

        // Next call must short-circuit immediately without hitting the downstream handler.
        var ex = await Assert.ThrowsAsync<ExternalServiceUnavailableException>(() =>
            client.GetMyFitnessProfileAsync());

        Assert.IsType<BrokenCircuitException>(ex.InnerException);
        Assert.Equal(callsBeforeOpen, handler.CallCount);
    }

    [Theory]
    [InlineData("{invalid json")]
    [InlineData("null")]
    public async Task GetMyFitnessProfileAsync_InvalidOrNullJsonPayload_ThrowsJsonException(string body)
    {
        var handler = new StubHttpMessageHandler((_, _) => Task.FromResult(
            JsonResponse(HttpStatusCode.OK, body)));

        using var provider = BuildServiceProvider(
            handler,
            configureHttpContext: ctx => ctx.Request.Headers.Authorization = "Bearer user-jwt");

        var client = provider.GetRequiredService<IFitnessProfileClient>();

        await Assert.ThrowsAsync<JsonException>(() => client.GetMyFitnessProfileAsync());
    }

    [Fact]
    public async Task CurrentUserTokenHandler_IgnoresMissingNonBearerAndDuplicateHeaders_AndPreservesExplicitHeader()
    {
        var handler = new StubHttpMessageHandler((_, _) => Task.FromResult(
            JsonResponse(HttpStatusCode.OK, ValidReadyJson)));

        // Case 1: Multiple Authorization headers must not be forwarded.
        using (var duplicateProvider = BuildServiceProvider(
            handler,
            configureHttpContext: ctx =>
                ctx.Request.Headers.Authorization = new[] { "Bearer token-1", "Bearer token-2" }))
        {
            var client = duplicateProvider.GetRequiredService<IFitnessProfileClient>();
            await client.GetMyFitnessProfileAsync();
            Assert.Null(handler.CapturedRequests[^1].Authorization);
        }

        // Case 2: Non-Bearer scheme must not be forwarded.
        using (var basicProvider = BuildServiceProvider(
            handler,
            configureHttpContext: ctx =>
                ctx.Request.Headers.Authorization = "Basic dXNlcjpwYXNz"))
        {
            var client = basicProvider.GetRequiredService<IFitnessProfileClient>();
            await client.GetMyFitnessProfileAsync();
            Assert.Null(handler.CapturedRequests[^1].Authorization);
        }

        // Case 3: Explicit request Authorization header must not be overwritten.
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Authorization = "Bearer incoming-context-token";
        var tokenHandler = new CurrentUserTokenHandler(new HttpContextAccessor { HttpContext = httpContext })
        {
            InnerHandler = handler
        };
        using var invoker = new HttpMessageInvoker(tokenHandler);
        using var request = new HttpRequestMessage(HttpMethod.Get, "http://fitness-profile-service:8080/test");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "explicit-token");

        await invoker.SendAsync(request, CancellationToken.None);

        Assert.Equal("explicit-token", handler.CapturedRequests[^1].Authorization?.Parameter);
    }

    [Fact]
    public async Task AddInfrastructure_ConfiguresExpectedResilienceSettingsAndDisablesUnsafeMethodRetries()
    {
        var services = CreateBaseServices();
        using var provider = services.BuildServiceProvider();

        var optionsMonitor = provider.GetRequiredService<IOptionsMonitor<HttpStandardResilienceOptions>>();
        var options = optionsMonitor.Get($"{nameof(IFitnessProfileClient)}-standard");

        Assert.Equal(3, options.Retry.MaxRetryAttempts);
        Assert.Equal(DelayBackoffType.Exponential, options.Retry.BackoffType);
        Assert.True(options.Retry.UseJitter);
        Assert.Equal(TimeSpan.FromMilliseconds(200), options.Retry.Delay);
        Assert.Equal(TimeSpan.FromSeconds(3), options.AttemptTimeout.Timeout);
        Assert.Equal(TimeSpan.FromSeconds(10), options.TotalRequestTimeout.Timeout);
        Assert.Equal(TimeSpan.FromSeconds(30), options.CircuitBreaker.SamplingDuration);
        Assert.Equal(0.5, options.CircuitBreaker.FailureRatio);
        Assert.Equal(5, options.CircuitBreaker.MinimumThroughput);
        Assert.Equal(TimeSpan.FromSeconds(15), options.CircuitBreaker.BreakDuration);

        // Verify unsafe HTTP method (POST) is not retried while safe GET is retried on 503.
        var context = ResilienceContextPool.Shared.Get();
        try
        {
            using var postResponse = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            {
                RequestMessage = new HttpRequestMessage(HttpMethod.Post, "http://fitness-profile-service:8080/test")
            };
            using var getResponse = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            {
                RequestMessage = new HttpRequestMessage(HttpMethod.Get, "http://fitness-profile-service:8080/test")
            };

            var shouldRetryPost = await options.Retry.ShouldHandle(new RetryPredicateArguments<HttpResponseMessage>(
                context,
                Outcome.FromResult(postResponse),
                attemptNumber: 0));

            var shouldRetryGet = await options.Retry.ShouldHandle(new RetryPredicateArguments<HttpResponseMessage>(
                context,
                Outcome.FromResult(getResponse),
                attemptNumber: 0));

            Assert.False(shouldRetryPost);
            Assert.True(shouldRetryGet);
        }
        finally
        {
            ResilienceContextPool.Shared.Return(context);
        }
    }

    private static ServiceCollection CreateBaseServices(Action<HttpContext>? configureHttpContext = null)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] =
                    "Server=127.0.0.1,14330;Database=TrainingDb;User Id=sa;Password=Test1234!;TrustServerCertificate=True;",
                ["Services:FitnessProfile:BaseUrl"] = "http://fitness-profile-service:8080/"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();

        var httpContext = new DefaultHttpContext();
        configureHttpContext?.Invoke(httpContext);
        services.AddSingleton<IHttpContextAccessor>(new HttpContextAccessor { HttpContext = httpContext });

        services.AddInfrastructure(configuration);
        return services;
    }

    private static ServiceProvider BuildServiceProvider(
        HttpMessageHandler primaryHandler,
        Action<HttpContext>? configureHttpContext = null,
        bool fastResilienceTimings = false,
        Action<HttpStandardResilienceOptions>? configureResilience = null)
    {
        var services = CreateBaseServices(configureHttpContext);

        services.AddHttpClient<IFitnessProfileClient, FitnessProfileClient>()
            .ConfigurePrimaryHttpMessageHandler(() => primaryHandler);

        if (fastResilienceTimings || configureResilience is not null)
        {
            services.Configure<HttpStandardResilienceOptions>(
                $"{nameof(IFitnessProfileClient)}-standard",
                options =>
                {
                    if (fastResilienceTimings)
                    {
                        options.Retry.Delay = TimeSpan.FromMilliseconds(10);
                        options.Retry.UseJitter = false;
                    }

                    configureResilience?.Invoke(options);
                });
        }

        return services.BuildServiceProvider();
    }

    private static HttpResponseMessage JsonResponse(HttpStatusCode statusCode, string json) =>
        new(statusCode)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    private sealed record CapturedRequest(
        HttpMethod Method,
        Uri? RequestUri,
        AuthenticationHeaderValue? Authorization);

    private sealed class StubHttpMessageHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
        : HttpMessageHandler
    {
        private readonly List<CapturedRequest> _capturedRequests = [];

        public int CallCount => _capturedRequests.Count;
        public IReadOnlyList<CapturedRequest> CapturedRequests => _capturedRequests;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            _capturedRequests.Add(new CapturedRequest(
                request.Method,
                request.RequestUri,
                request.Headers.Authorization));

            return await handler(request, cancellationToken);
        }
    }
}
