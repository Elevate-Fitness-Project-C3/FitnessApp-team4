using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Persistence;
using Microsoft.EntityFrameworkCore.Storage;

namespace FitnessProfileService.Infrastructure.Repositories
{
    public sealed class UnitOfWork : IUnitOfWork
    {

        private readonly FitnessProfileDbContext _context;

        private IDbContextTransaction? _transaction;

        private int _depth;

        public UnitOfWork(FitnessProfileDbContext context)
        {
            _context = context;
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }

        public async Task ExecuteAsync(Func<Task> action, CancellationToken cancellationToken = default)
        {

            ArgumentNullException.ThrowIfNull(action);

            var isOuterTransaction = _depth == 0;

            if (isOuterTransaction)
            {
                _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            }

            _depth++;

            try
            {
                await action();

                if (isOuterTransaction)
                {
                    await _context.SaveChangesAsync(cancellationToken);
                    await _transaction!.CommitAsync(cancellationToken);
                }
            }
            catch
            {
                if (isOuterTransaction && _transaction is not null)
                {
                    try
                    {
                        await _transaction.RollbackAsync(CancellationToken.None);
                    }
                    catch
                    {

                    }
                }

                throw;
            }
            finally
            {
                _depth--;

                if (isOuterTransaction && _transaction is not null)
                {
                    try
                    {
                        await _transaction.DisposeAsync();
                    }
                    finally
                    {
                        _transaction = null;
                    }
                }
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _transaction = null;
        }

        public async ValueTask DisposeAsync()
        {
            if (_transaction is not null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

    }
}
