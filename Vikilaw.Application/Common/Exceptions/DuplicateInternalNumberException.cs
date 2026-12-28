namespace Vikilaw.Application.Common.Exceptions;

public sealed class DuplicateInternalNumberException : Exception
{
    public DuplicateInternalNumberException()
        : base("A matter with the same internal number already exists for this lawyer.")
    {
    }

    public DuplicateInternalNumberException(Exception innerException)
        : base("A matter with the same internal number already exists for this lawyer.", innerException)
    {
    }
}
