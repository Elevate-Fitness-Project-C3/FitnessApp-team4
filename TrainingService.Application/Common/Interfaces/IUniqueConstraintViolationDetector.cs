namespace TrainingService.Application.Common.Interfaces;

public interface IUniqueConstraintViolationDetector
{
    bool IsViolation(Exception exception, string constraintName);
}