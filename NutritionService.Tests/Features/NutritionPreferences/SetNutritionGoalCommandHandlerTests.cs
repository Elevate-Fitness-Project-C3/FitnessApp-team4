using System.Reflection;
using FluentValidation;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NutritionService.Data.UnitOfWork;
using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Features.NutritionPreferences.Commands;
using NutritionService.Features.NutritionPreferences.Validation;
using Xunit;

namespace NutritionService.Tests.Features.NutritionPreferences;

public sealed class SetNutritionGoalCommandHandlerTests
{
    private static SetNutritionGoalCommandHandler CreateHandler(
        InMemoryNutritionPreferenceRepository repository,
        FakeUnitOfWork unitOfWork,
        FakeCurrentUserService currentUser) =>
        new(repository, unitOfWork, currentUser, new NutritionPreferenceValidator());

    [Fact]
    public async Task Handle_FirstTimeUser_CreatesPreferenceInsideUnitOfWork()
    {
        var repository = new InMemoryNutritionPreferenceRepository();
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUserService("user-a");
        var handler = CreateHandler(repository, unitOfWork, currentUser);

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
        var handler = CreateHandler(repository, unitOfWork, currentUser);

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
        var handler = CreateHandler(repository, unitOfWork, currentUser);

        await handler.Handle(new SetNutritionGoalCommand(NutritionGoal.GradualLoss), CancellationToken.None);

        currentUser.UserId = "user-b";
        await handler.Handle(new SetNutritionGoalCommand(NutritionGoal.GradualGain), CancellationToken.None);

        Assert.Equal(2, repository.All.Count);
        var userAPref = await repository.GetByUserIdAsync("user-a");
        var userBPref = await repository.GetByUserIdAsync("user-b");

        Assert.Equal(NutritionGoal.GradualLoss, userAPref!.Goal);
        Assert.Equal(NutritionGoal.GradualGain, userBPref!.Goal);
    }

    [Fact]
    public async Task Handle_UserIdExceedingMaxLength_ThrowsValidationExceptionFromEntityValidator()
    {
        var repository = new InMemoryNutritionPreferenceRepository();
        var unitOfWork = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUserService(new string('u', NutritionPreferenceValidator.MaxUserIdLength + 1));
        var handler = CreateHandler(repository, unitOfWork, currentUser);

        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.Handle(new SetNutritionGoalCommand(NutritionGoal.Maintain), CancellationToken.None));

        Assert.Empty(repository.All);
    }

    [Fact]
    public async Task Handle_ConcurrentFirstTimeInsertUniqueViolation_DetachesAndRetriesAsUpdate()
    {
        var repository = new InMemoryNutritionPreferenceRepository();
        var currentUser = new FakeCurrentUserService("user-race");

        var racingUnitOfWork = new ConcurrentConflictOnceUnitOfWork(() =>
        {
            // Simulate another concurrent request winning the insert before our commit.
            repository.Add(new NutritionPreference
            {
                UserId = "user-race",
                Goal = NutritionGoal.Maintain,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            });

            throw new DbUpdateException(
                "Duplicate key",
                CreateSqlException(2601, "Cannot insert duplicate key row in object 'dbo.NutritionPreferences' with unique index 'IX_NutritionPreferences_UserId'."));
        });

        var handler = new SetNutritionGoalCommandHandler(
            repository,
            racingUnitOfWork,
            currentUser,
            new NutritionPreferenceValidator());

        var response = await handler.Handle(new SetNutritionGoalCommand(NutritionGoal.GradualLoss), CancellationToken.None);

        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.False(response.Data.IsCreated);
        Assert.Equal(NutritionGoal.GradualLoss, response.Data.Goal);
        Assert.Equal(2, racingUnitOfWork.ExecuteCallCount);
        Assert.Single(repository.All);
        Assert.Equal(NutritionGoal.GradualLoss, repository.All[0].Goal);
    }

    private static SqlException CreateSqlException(int number, string message)
    {
        var sqlErrorCtor = typeof(SqlError)
            .GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance)
            .OrderByDescending(c => c.GetParameters().Length)
            .First();

        var errorArgs = sqlErrorCtor.GetParameters().Select(p =>
            p.ParameterType == typeof(int) && p.Name == "infoNumber" ? (object?)number
            : p.ParameterType == typeof(string) && p.Name == "errorMessage" ? message
            : p.ParameterType.IsValueType ? Activator.CreateInstance(p.ParameterType) : null).ToArray();

        var sqlError = (SqlError)sqlErrorCtor.Invoke(errorArgs);

        var collectionCtor = typeof(SqlErrorCollection)
            .GetConstructor(BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null)!;
        var collection = (SqlErrorCollection)collectionCtor.Invoke(null);
        typeof(SqlErrorCollection)
            .GetMethod("Add", BindingFlags.NonPublic | BindingFlags.Instance)!
            .Invoke(collection, [sqlError]);

        var createMethod = typeof(SqlException)
            .GetMethods(BindingFlags.NonPublic | BindingFlags.Static)
            .First(m => m.Name == "CreateException" && m.GetParameters().Length == 2);

        return (SqlException)createMethod.Invoke(null, [collection, "16.0.0"])!;
    }

    private sealed class ConcurrentConflictOnceUnitOfWork(Action onFirstExecuteCommit) : IUnitOfWork
    {
        public int ExecuteCallCount { get; private set; }

        public Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken = default) =>
            ExecuteAsync<object?>(async ct => { await action(ct); return null; }, cancellationToken);

        public async Task<TResult> ExecuteAsync<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken = default)
        {
            ExecuteCallCount++;
            var result = await action(cancellationToken);

            if (ExecuteCallCount == 1)
            {
                onFirstExecuteCommit();
            }

            return result;
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(1);
        public Task CreateSavepointAsync(string savepointName, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task RollbackToSavepointAsync(string savepointName, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
