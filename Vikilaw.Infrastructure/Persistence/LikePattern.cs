namespace Vikilaw.Infrastructure.Persistence;

internal static class LikePattern
{
    /// <summary>Escapes LIKE wildcards, using backslash as the escape character.</summary>
    public static string Escape(string value) =>
        value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal);
}
