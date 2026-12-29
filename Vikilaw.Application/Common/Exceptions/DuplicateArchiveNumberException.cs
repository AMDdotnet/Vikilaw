namespace Vikilaw.Application.Common.Exceptions;

public sealed class DuplicateArchiveNumberException : Exception
{
    public DuplicateArchiveNumberException()
        : base("A matter with the same archive number already exists for this lawyer.")
    {
    }

    public DuplicateArchiveNumberException(Exception innerException)
        : base("A matter with the same archive number already exists for this lawyer.", innerException)
    {
    }
}
