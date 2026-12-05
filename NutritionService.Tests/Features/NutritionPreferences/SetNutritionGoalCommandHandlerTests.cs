using NutritionService.Enums;
using NutritionService.Features.NutritionPreferences.Commands;
using Xunit;

namespace NutritionService.Tests.Features.NutritionPreferences;

public sealed class SetNutritionGoalCommandHandlerTests
{
    [Fact]
    public async Task Handle_FirstTimeUser_CreatesPreferenceInsideUnitOfWork()
    {
        var repository = new InMemoryNutritionPreferenceRepository();
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUserService("user-a");
        var handler = new SetNutritionGoalCommandHandler(repository, unitOfWork, currentUser);

        var response = await handler.Handle(new SetNutritionGoalCommand(NutritionGoal.GradualLoss), CancellationToken.None);

        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.Equal(NutritionGoal.GradualLoss, response.Data.Goal);
        Assert.True(response.Data.IsCreated);
        Assert.Equal(1, unitOfWork.ExecuteCallCount);
        Assert.Single(repository.All);
        Assert.NotEqual(Guid.Empty, repository.All[0].Id);
        Assert.Equal("user-a", repository.All[0].UserId);
    }

    [Fact]
    public async Task Handle_ExistingPreference_UpdatesWithoutCreatingDuplicateRecordAndPreservesCreatedAt()
    {
        var repository = new InMemoryNutritionPreferenceRepository();
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUserService("user-a");
        var handler = new SetNutritionGoalCommandHandler(repository, unitOfWork, currentUser);

        var first = await handler.Handle(new SetNutritionGoalCommand(NutritionGoal.GradualLoss), CancellationToken.None);
        var originalCreatedAt = repository.All[0].CreatedAtUtc;

        var second = await handler.Handle(new SetNutritionGoalCommand(NutritionGoal.Maintain), CancellationToken.None);

        Assert.True(second.Success);
        Assert.NotNull(second.Data);
        Assert.Equal(NutritionGoal.Maintain, second.Data.Goal);
        Assert.False(second.Data.IsCreated);
        Assert.True(second.Data.UpdatedAtUtc >= first.Data!.UpdatedAtUtc);
        Assert.Single(repository.All);
        Assert.Equal(originalCreatedAt, repository.All[0].CreatedAtUtc);
        Assert.Equal(NutritionGoal.Maintain, repository.All[0].Goal);
    }

    [Fact]
    public async Task Handle_MultipleAuthenticatedUsers_IsolatesOwnershipPerUser()
    {
        var repository = new InMemoryNutritionPreferenceRepository();
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUserService("user-a");
        var handler = new SetNutritionGoalCommandHandler(repository, unitOfWork, currentUser);

        await handler.Handle(new SetNutritionGoalCommand(NutritionGoal.GradualLoss), CancellationToken.None);

        currentUser.UserId = "user-b";
        await handler.Handle(new SetNutritionGoalCommand(NutritionGoal.GradualGain), CancellationToken.None);

        Assert.Equal(2, repository.All.Count);
        var userAPref = await repository.GetByUserIdAsync("user-a");
        var userBPref = await repository.GetByUserIdAsync("user-b");

        Assert.Equal(NutritionGoal.GradualLoss, userAPref!.Goal);
        Assert.Equal(NutritionGoal.GradualGain, userBPref!.Goal);
    }
}
