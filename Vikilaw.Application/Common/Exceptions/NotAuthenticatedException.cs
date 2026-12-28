namespace Vikilaw.Application.Common.Exceptions;

public sealed class NotAuthenticatedException : Exception
{
    public NotAuthenticatedException()
        : base("The current user is not authenticated.")
    {
    }

    public NotAuthenticatedException(string message)
        : base(message)
    {
    }
}
