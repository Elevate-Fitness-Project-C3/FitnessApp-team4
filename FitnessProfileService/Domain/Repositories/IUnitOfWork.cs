namespace FitnessProfileService.Domain.Repositories
{
    public interface IUnitOfWork : IAsyncDisposable, IDisposable
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        Task ExecuteAsync(Func<Task> action, CancellationToken cancellationToken = default);
    }
}
