using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NutritionService.Common.Authentication;
using NutritionService.Common.Responses;

namespace NutritionService.Common.Extensions;

// Grouped here instead of Program.cs purely to keep Program.cs clean and organized.
public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .Validate(
                options =>
                    !string.IsNullOrWhiteSpace(options.Issuer) &&
                    !string.IsNullOrWhiteSpace(options.Audience) &&
                    Uri.TryCreate(options.JwksUrl, UriKind.Absolute, out _),
                "Invalid JWT configuration. Issuer, Audience, and a valid absolute JwksUrl must be provided.")
            .ValidateOnStart();

        services.AddHttpClient(JwksKeyCache.HttpClientName, client =>
        {
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        services.AddSingleton<JwksKeyCache>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>, JwksKeyCache>((options, jwtOptions, jwksCache) =>
            {
                options.MapInboundClaims = false;
                options.IncludeErrorDetails = false;

                // Authenticated but not allowed (e.g. a User calling an Admin-only endpoint):
                // return the same EndpointResponse envelope used by every other error.
                options.Events = new JwtBearerEvents
                {
                    OnForbidden = async context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        await context.Response.WriteAsJsonAsync(
                            EndpointResponse<object>.Fail(
                                StatusCodes.Status403Forbidden,
                                "You do not have permission to perform this action."));
                    }
                };

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Value.Issuer,

                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Value.Audience,

                    ValidateLifetime = true,
                    RequireExpirationTime = true,

                    RequireSignedTokens = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKeyResolver = (_, _, kid, _) => jwksCache.GetKeys(kid),

                    ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
                    NameClaimType = "sub",
                    RoleClaimType = "role",
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        services.AddAuthorization(AuthorizationPolicies.Register);

        return services;
    }
}
