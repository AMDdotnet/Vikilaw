namespace Vikilaw.Application.Documents;

public static class DocumentRules
{
    public const long MaxSizeBytes = 25 * 1024 * 1024;

    public const int MaxSizeMegabytes = 25;

    public const int FileNameMaxLength = 255;

    public const int DescriptionMaxLength = 1000;

    public const int SearchTextMaxLength = 100;

    public const int MaxSearchTokens = 5;

    public const int DefaultPageSize = 20;

    public const int MaxPageSize = 100;
}
