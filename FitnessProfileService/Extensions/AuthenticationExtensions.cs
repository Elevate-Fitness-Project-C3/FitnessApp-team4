using FitnessProfileService.Common.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace FitnessProfileService.Extensions;

public static class AuthenticationExtensions
{

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {

        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .Validate(
                options =>
                    !string.IsNullOrWhiteSpace(options.Issuer) &&
                    !string.IsNullOrWhiteSpace(options.Audience),
                "Invalid JWT configuration. Issuer and Audience must be provided.")
            .ValidateOnStart();



        services.AddOptions<RsaKeyOptions>()
            .BindConfiguration(RsaKeyOptions.SectionName)
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.PublicKeyPath),
                           "Invalid RSA key configuration. RSA Public Key Path must be provided."
            )
            .ValidateOnStart();



        services.AddSingleton<RsaPublicKeyProvider>();


        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer();


        services.AddOptions<JwtBearerOptions>(
                JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>, RsaPublicKeyProvider>(
            
                    (options, jwtOptions, rsaPublicKeyProvider) =>
                    {
                        options.MapInboundClaims = false;
                        options.IncludeErrorDetails = false;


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

                            IssuerSigningKey = rsaPublicKeyProvider.ValidationKey,


                            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],

                            NameClaimType = JwtRegisteredClaimNames.Sub,
                            RoleClaimType = "role",


                            ClockSkew = TimeSpan.FromSeconds(30)


                        };

                    });

        services.AddAuthorization();


        return services;
    }
}
