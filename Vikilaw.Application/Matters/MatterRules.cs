namespace Vikilaw.Application.Matters;

public static class MatterRules
{
    public const int InternalNumberMaxLength = 50;

    public const int CourtCaseNumberMaxLength = 50;

    public const int TitleMaxLength = 300;

    public const int SubjectMaxLength = 300;

    public const int DescriptionMaxLength = 4000;

    public const int RoleInMatterMaxLength = 100;

    public const int LinkNotesMaxLength = 2000;

    public const int SearchTextMaxLength = 100;

    public const int MaxSearchTokens = 5;

    public const int MaxPageSize = 100;

    public const int DefaultPageSize = 20;

    /// <summary>سقف فنی برای جلوگیری از درخواست‌های غیرمنطقی؛ BRD سقفی تعریف نکرده است.</summary>
    public const int MaxClientsPerMatter = 50;

    public const int MinFilterYear = 1900;

    public const int MaxFilterYear = 2200;
}
