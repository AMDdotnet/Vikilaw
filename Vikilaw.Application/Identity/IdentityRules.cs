namespace Vikilaw.Application.Identity;

/// <summary>
/// محدودیت‌های مشترک بین اعتبارسنجی Application و پیکربندی Identity / EF Core.
/// </summary>
public static class IdentityRules
{
    public const int NameMaxLength = 50;

    public const int EmailMaxLength = 256;

    public const int PasswordMinLength = 10;

    public const int PasswordMaxLength = 100;

    /// <summary>
    /// حداکثر طول ستون Lawyers.TimeZoneId در دیتابیس.
    /// </summary>
    public const int TimeZoneIdMaxLength = 30;
}
