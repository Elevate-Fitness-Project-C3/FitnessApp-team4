using System.Security.Claims;

namespace NutritionService.Common.CurrentUser;

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public string UserId
    {
        get
        {
            var userId = httpContextAccessor.HttpContext?.User.FindFirstValue("sub");

            return !string.IsNullOrWhiteSpace(userId)
                ? userId
                : throw new UnauthorizedAccessException("The authenticated user ID could not be determined.");
        }
    }
}
