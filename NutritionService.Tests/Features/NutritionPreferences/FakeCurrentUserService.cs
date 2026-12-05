using NutritionService.Common.CurrentUser;

namespace NutritionService.Tests.Features.NutritionPreferences;

internal sealed class FakeCurrentUserService(string userId) : ICurrentUserService
{
    public string UserId { get; set; } = userId;
}
