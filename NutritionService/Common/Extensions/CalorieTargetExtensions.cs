using Microsoft.Extensions.Options;
using NutritionService.Common.Integrations.FitnessProfile;
using NutritionService.Features.CalorieTargets.Policies;
using NutritionService.Features.CalorieTargets.Validation;

namespace NutritionService.Common.Extensions;

// Grouped here instead of Program.cs purely to keep Program.cs clean and organized.
public static class CalorieTargetExtensions
{
    public static IServiceCollection AddCalorieTargetServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(TimeProvider.System);

        var policyValidator = new CalorieTargetPolicyOptionsValidator();
        services.AddOptions<CalorieTargetPolicyOptions>()
            .Bind(configuration.GetSection(CalorieTargetPolicyOptions.SectionName))
            .Validate(
                options => policyValidator.Validate(options).IsValid,
                "Invalid CalorieTargetPolicy configuration.")
            .ValidateOnStart();

        services.AddScoped<ICalorieTargetPolicy, CalorieTargetPolicy>();

        services.AddOptions<FitnessProfileClientOptions>()
            .Bind(configuration.GetSection(FitnessProfileClientOptions.SectionName))
            .Validate(
                options =>
                    Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _) &&
                    !string.IsNullOrWhiteSpace(options.TdeeEndpointPath) &&
                    options.TimeoutSeconds > 0 &&
                    options.RetryCount >= 1 &&
                    options.MaxTdeeAgeDays >= 0,
                "Invalid FitnessProfile client configuration.")
            .ValidateOnStart();

        var fitnessProfileOptions = configuration
            .GetSection(FitnessProfileClientOptions.SectionName)
            .Get<FitnessProfileClientOptions>() ?? new FitnessProfileClientOptions();

        services.AddTransient<BearerTokenForwardingHandler>();

        services.AddHttpClient<IFitnessProfileClient, FitnessProfileClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<FitnessProfileClientOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            })
            .AddHttpMessageHandler<BearerTokenForwardingHandler>()
            .AddStandardResilienceHandler(options =>
            {
                var attemptSeconds = Math.Max(1, fitnessProfileOptions.TimeoutSeconds);
                var retryCount = Math.Max(1, fitnessProfileOptions.RetryCount);

                options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(attemptSeconds);
                options.Retry.MaxRetryAttempts = retryCount;
                options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(attemptSeconds * (retryCount + 1) + 1);
                options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(Math.Max(attemptSeconds * 2 + 5, 30));
            });

        return services;
    }
}
