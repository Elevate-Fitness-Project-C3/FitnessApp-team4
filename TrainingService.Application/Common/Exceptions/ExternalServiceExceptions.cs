namespace TrainingService.Application.Common.Exceptions;

public sealed class ExternalServiceTimeoutException : Exception
{
    public ExternalServiceTimeoutException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

public sealed class ExternalServiceUnavailableException : Exception
{
    public ExternalServiceUnavailableException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
