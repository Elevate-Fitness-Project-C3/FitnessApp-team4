using Microsoft.AspNetCore.Authorization;

namespace NutritionService.Common.Authentication;

public static class AuthorizationPolicies
{
    public const string AdminRole = "Admin";

    public const string AdminOnly = "AdminOnly";

    public static void Register(AuthorizationOptions options)
    {
        options.AddPolicy(AdminOnly, policy => policy
            .RequireAuthenticatedUser()
            .RequireRole(AdminRole));
    }
}
