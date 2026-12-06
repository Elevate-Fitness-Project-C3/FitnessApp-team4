using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Features.NutritionPreferences.Queries;
using Xunit;

namespace NutritionService.Tests.Features.NutritionPreferences;

public sealed class GetMyNutritionPreferenceQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenNoPreferenceSaved_ReturnsSelectionPrompt()
    {
        var repository = new InMemoryNutritionPreferenceRepository();
        var currentUser = new FakeCurrentUserService("user-new");
        var handler = new GetMyNutritionPreferenceQueryHandler(repository, currentUser);

        var response = await handler.Handle(new GetMyNutritionPreferenceQuery(), CancellationToken.None);

        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.False(response.Data.HasPreference);
        Assert.Null(response.Data.Goal);
        Assert.Null(response.Data.UpdatedAtUtc);
        Assert.Equal(GetMyNutritionPreferenceQueryHandler.MissingPreferencePrompt, response.Data.Prompt);
    }

    [Fact]
    public async Task Handle_WhenPreferenceExists_ReturnsOnlyAuthenticatedUsersGoal()
    {
        var repository = new InMemoryNutritionPreferenceRepository();
        var savedAt = new DateTime(2026, 12, 5, 12, 0, 0, DateTimeKind.Utc);
        repository.Add(new NutritionPreference
        {
            UserId = "user-a",
            Goal = NutritionGoal.Maintain,
            CreatedAtUtc = savedAt,
            UpdatedAtUtc = savedAt
        });
        repository.Add(new NutritionPreference
        {
            UserId = "user-b",
            Goal = NutritionGoal.GradualGain,
            CreatedAtUtc = savedAt,
            UpdatedAtUtc = savedAt
        });

        var currentUser = new FakeCurrentUserService("user-a");
        var handler = new GetMyNutritionPreferenceQueryHandler(repository, currentUser);

        var response = await handler.Handle(new GetMyNutritionPreferenceQuery(), CancellationToken.None);

        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.True(response.Data.HasPreference);
        Assert.Equal(NutritionGoal.Maintain, response.Data.Goal);
        Assert.Equal(savedAt, response.Data.UpdatedAtUtc);
        Assert.Null(response.Data.Prompt);
    }

    [Fact]
    public async Task Handle_UserWithNoGoalCannotReadAnotherUsersPreference()
    {
        var repository = new InMemoryNutritionPreferenceRepository();
        var now = DateTime.UtcNow;
        repository.Add(new NutritionPreference
        {
            UserId = "user-a",
            Goal = NutritionGoal.GradualLoss,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        });

        var currentUser = new FakeCurrentUserService("user-b");
        var handler = new GetMyNutritionPreferenceQueryHandler(repository, currentUser);

        var response = await handler.Handle(new GetMyNutritionPreferenceQuery(), CancellationToken.None);

        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.False(response.Data.HasPreference);
        Assert.Null(response.Data.Goal);
    }
}
