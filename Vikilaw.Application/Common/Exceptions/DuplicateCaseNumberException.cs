namespace Vikilaw.Application.Common.Exceptions;

public sealed class DuplicateCaseNumberException : Exception
{
    public DuplicateCaseNumberException()
        : base("A matter with the same number already exists for this lawyer.")
    {
    }

    public DuplicateCaseNumberException(Exception innerException)
        : base("A matter with the same number already exists for this lawyer.", innerException)
    {
    }
}
