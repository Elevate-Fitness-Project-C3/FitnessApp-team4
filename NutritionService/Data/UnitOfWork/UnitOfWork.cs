using Microsoft.EntityFrameworkCore.Storage;

namespace NutritionService.Data.UnitOfWork;

public sealed class UnitOfWork(NutritionDbContext context) : IUnitOfWork, IAsyncDisposable
{
    private IDbContextTransaction? _transaction;
    private int _depth;
    private string? _activeSavepointName;

    public async Task ExecuteAsync(
        Func<CancellationToken, Task> action,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(action);

        await ExecuteAsync<object?>(async ct =>
        {
            await action(ct);
            return null;
        }, cancellationToken);
    }

    public async Task<TResult> ExecuteAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(action);

        // Only the outermost caller owns the database transaction lifecycle.
        var isOutermost = _depth == 0;

        if (isOutermost)
        {
            _transaction = await context.Database.BeginTransactionAsync(cancellationToken);
            _activeSavepointName = null;
        }

        _depth++;

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            var result = await action(cancellationToken);

            if (_depth == 1)
            {
                await context.SaveChangesAsync(cancellationToken);
                await _transaction!.CommitAsync(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (_depth == 1 && _transaction is not null)
            {
                if (!string.IsNullOrWhiteSpace(_activeSavepointName))
                {
                    await _transaction.RollbackToSavepointAsync(_activeSavepointName, CancellationToken.None);
                }
                else
                {
                    await _transaction.RollbackAsync(CancellationToken.None);
                }
            }

            throw;
        }
        finally
        {
            _depth--;

            if (_depth == 0 && _transaction is not null)
            {
                try
                {
                    await _transaction.DisposeAsync();
                }
                finally
                {
                    _transaction = null;
                    _activeSavepointName = null;
                }
            }
        }
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }

    public async Task CreateSavepointAsync(
        string savepointName,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(savepointName);
        EnsureActiveTransaction();

        await context.SaveChangesAsync(cancellationToken);
        await _transaction!.CreateSavepointAsync(savepointName, cancellationToken);
        _activeSavepointName = savepointName;
    }

    public async Task RollbackToSavepointAsync(
        string savepointName,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(savepointName);
        EnsureActiveTransaction();

        await _transaction!.RollbackToSavepointAsync(savepointName, cancellationToken);

        if (string.Equals(_activeSavepointName, savepointName, StringComparison.Ordinal))
        {
            _activeSavepointName = null;
        }
    }

    private void EnsureActiveTransaction()
    {
        if (_transaction is null)
        {
            throw new InvalidOperationException("No active database transaction.");
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
            _activeSavepointName = null;
        }
    }
}
