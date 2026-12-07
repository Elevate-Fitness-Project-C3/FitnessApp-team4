namespace NutritionService.Data.UnitOfWork;

public interface IUnitOfWork
{
    Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken = default);

    Task<TResult> ExecuteAsync<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task CreateSavepointAsync(string savepointName, CancellationToken cancellationToken = default);

    Task RollbackToSavepointAsync(string savepointName, CancellationToken cancellationToken = default);
}
