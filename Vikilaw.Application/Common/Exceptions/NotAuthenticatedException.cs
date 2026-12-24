namespace Vikilaw.Application.Common.Exceptions;

/// <summary>
/// زمانی پرتاب می‌شود که عملیاتی نیازمند وکیل احراز هویت‌شده باشد ولی کاربر جاری شناسایی نشود.
/// </summary>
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
