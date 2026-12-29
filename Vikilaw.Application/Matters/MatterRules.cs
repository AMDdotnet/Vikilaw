namespace Vikilaw.Application.Matters;

public static class MatterRules
{
    public const int ArchiveNumberMaxLength = 50;

    public const int CaseNumberMaxLength = 50;

    public const int TitleMaxLength = 300;

    public const int SubjectMaxLength = 300;

    public const int DescriptionMaxLength = 4000;

    public const int RoleInMatterMaxLength = 100;

    public const int LinkNotesMaxLength = 2000;

    public const int SearchTextMaxLength = 100;

    public const int MaxSearchTokens = 5;

    public const int MaxPageSize = 100;

    public const int DefaultPageSize = 20;

    public const int MaxClientsPerMatter = 50;

    public const int MinFilterYear = 1900;

    public const int MaxFilterYear = 2200;
}
