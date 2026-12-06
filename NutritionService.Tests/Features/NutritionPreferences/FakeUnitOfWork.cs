using NutritionService.Data.UnitOfWork;

namespace NutritionService.Tests.Features.NutritionPreferences;

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int ExecuteCallCount { get; private set; }

    public async Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken = default)
    {
        ExecuteCallCount++;
        await action(cancellationToken);
    }

    public async Task<TResult> ExecuteAsync<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken = default)
    {
        ExecuteCallCount++;
        return await action(cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(1);

    public Task CreateSavepointAsync(string savepointName, CancellationToken cancellationToken = default) => Task.CompletedTask;

    public Task RollbackToSavepointAsync(string savepointName, CancellationToken cancellationToken = default) => Task.CompletedTask;
}
