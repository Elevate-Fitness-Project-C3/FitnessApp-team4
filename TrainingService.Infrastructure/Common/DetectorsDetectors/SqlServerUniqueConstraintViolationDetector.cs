using Microsoft.Data.SqlClient;
using TrainingService.Application.Common.Interfaces;

namespace TrainingService.Infrastructure.Common.DetectorsDetectors;

public class SqlServerUniqueConstraintViolationDetector
    : IUniqueConstraintViolationDetector
{
    public bool IsViolation(Exception exception, string constraintName)
    {
        var currentException = exception;

        while (currentException is not null)
        {
            if (currentException is SqlException sqlException &&
                sqlException.Number is 2601 or 2627 &&
                sqlException.Message.Contains(
                    constraintName,
                    StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            currentException = currentException.InnerException;
        }

        return false;
    }
}