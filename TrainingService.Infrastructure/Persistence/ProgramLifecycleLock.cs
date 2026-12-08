using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;

namespace TrainingService.Infrastructure.Persistence;

public sealed class ProgramLifecycleLock(TrainingDbContext context) : IProgramLifecycleLock
{
    public async Task<bool> TryAcquireAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is null)
            throw new InvalidOperationException("A transaction must be active before acquiring a program lifecycle lock.");

        var resource = $"training-lifecycle:{userId:D}";
        try
        {
            await context.Database.ExecuteSqlInterpolatedAsync($@"
                DECLARE @result int;
                EXEC @result = sys.sp_getapplock
                    @Resource = {resource}, @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction', @LockTimeout = 10000;
                IF @result < 0 THROW 51004, 'Training lifecycle lock unavailable.', 1;",
                cancellationToken);
            return true;
        }
        catch (SqlException ex) when (ex.Number == 51004)
        {
            return false;
        }
    }
}
