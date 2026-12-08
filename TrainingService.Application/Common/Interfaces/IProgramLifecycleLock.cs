namespace TrainingService.Application.Common.Interfaces;

public interface IProgramLifecycleLock
{
    Task<bool> TryAcquireAsync(Guid userId, CancellationToken cancellationToken);
}
