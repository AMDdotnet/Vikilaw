namespace Vikilaw.Application.Common.Exceptions;

public sealed class DuplicateNationalIdException : Exception
{
    public DuplicateNationalIdException()
        : base("An active client with the same national id already exists for this lawyer.")
    {
    }

    public DuplicateNationalIdException(Exception innerException)
        : base("An active client with the same national id already exists for this lawyer.", innerException)
    {
    }
}
