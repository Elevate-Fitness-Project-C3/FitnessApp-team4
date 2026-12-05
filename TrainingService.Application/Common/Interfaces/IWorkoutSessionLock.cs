using TrainingService.Domain.WorkoutSessions;

namespace TrainingService.Application.Common.Interfaces;

public interface IWorkoutSessionLock
{
    Task<WorkoutSession?> GetForUpdateAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default);
}