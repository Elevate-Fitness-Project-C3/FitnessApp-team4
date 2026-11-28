namespace FitnessProfileService.Domain.Repositories
{
    public interface IUnitOfWork : IAsyncDisposable, IDisposable
    {

        Task ExecuteAsync(Func<Task> action, CancellationToken cancellationToken = default);
    }
}
