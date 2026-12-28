namespace Vikilaw.Application.Matters;

public enum MatterUpdateOutcome
{
    Updated = 0,
    NotFound = 1,
    Archived = 2,
}

public enum MatterArchiveOutcome
{
    Archived = 0,
    NotFound = 1,
    AlreadyArchived = 2,
    NotClosed = 3,
}
