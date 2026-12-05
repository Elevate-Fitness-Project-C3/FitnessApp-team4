using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Domain.WorkoutSessions;

namespace TrainingService.Infrastructure.Persistence;

public class WorkoutSessionLock(
    TrainingDbContext context) : IWorkoutSessionLock
{
    public async Task<WorkoutSession?> GetForUpdateAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        if (context.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException(
                "A transaction must be active before acquiring a workout session lock.");
        }

        var sessions = await context.WorkoutSessions
            .FromSqlInterpolated($"""
                                  SELECT *
                                  FROM [WorkoutSessions] WITH (UPDLOCK, HOLDLOCK)
                                  WHERE [Id] = {sessionId}
                                    AND [IsDeleted] = 0
                                  """)
            .AsTracking()
            .ToListAsync(cancellationToken);

        return sessions.SingleOrDefault();
    }
}