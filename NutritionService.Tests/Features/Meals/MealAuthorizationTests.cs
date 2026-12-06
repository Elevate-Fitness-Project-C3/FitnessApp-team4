using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using NutritionService.Common.Authentication;
using NutritionService.Data.Configurations;
using NutritionService.Features.Meals.Endpoints;
using Xunit;

namespace NutritionService.Tests.Features.Meals;

public sealed class MealAuthorizationTests
{
    private static async Task<bool> IsAllowedAsync(string role)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthorization(AuthorizationPolicies.Register);
        using var provider = services.BuildServiceProvider();

        var identity = new ClaimsIdentity(
            [new Claim("sub", "user-1"), new Claim("role", role)],
            authenticationType: "test",
            nameType: "sub",
            roleType: "role");

        var result = await provider.GetRequiredService<IAuthorizationService>()
            .AuthorizeAsync(new ClaimsPrincipal(identity), null, AuthorizationPolicies.AdminOnly);

        return result.Succeeded;
    }

    [Fact]
    public async Task AdminOnlyPolicy_AllowsAdmin() => Assert.True(await IsAllowedAsync("Admin"));

    [Fact]
    public async Task AdminOnlyPolicy_RejectsRegularUser() => Assert.False(await IsAllowedAsync("User"));

    [Fact]
    public void MealEndpoints_WriteRoutesAreAdminOnly_ReadRoutesOnlyNeedAuthentication()
    {
        var app = WebApplication.CreateBuilder().Build();
        app.MapMealEndpoints();

        var endpoints = ((IEndpointRouteBuilder)app).DataSources
            .SelectMany(d => d.Endpoints)
            .OfType<RouteEndpoint>()
            .ToList();

        Assert.Equal(6, endpoints.Count);

        foreach (var endpoint in endpoints)
        {
            var methods = endpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods;
            var policies = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(a => a.Policy).ToList();
            var isRead = methods.Contains("GET");

            // Every meal endpoint requires authentication.
            Assert.NotEmpty(policies);

            if (isRead)
            {
                Assert.DoesNotContain(AuthorizationPolicies.AdminOnly, policies);
            }
            else
            {
                Assert.Contains(AuthorizationPolicies.AdminOnly, policies);
            }
        }
    }

    [Fact]
    public void SeedData_HasUniqueNamesAndIds_AndNonNegativeValues()
    {
        var meals = MealSeedData.Meals;

        Assert.NotEmpty(meals);
        Assert.Equal(meals.Count, meals.Select(m => m.Id).Distinct().Count());
        Assert.Equal(meals.Count, meals.Select(m => m.Name.ToLowerInvariant()).Distinct().Count());
        Assert.All(meals, m =>
        {
            Assert.True(m.Calories >= 0);
            Assert.True(m.ProteinGrams >= 0);
            Assert.True(m.IsActive);
        });
    }
}
