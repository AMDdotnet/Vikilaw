namespace Vikilaw.Application.Identity;

public sealed record TimeZoneOption(string Id, string DisplayName);

/// <summary>
/// فهرست محدود مناطق زمانی قابل انتخاب (شناسه‌های IANA).
/// همه‌ی شناسه‌ها کوتاه‌تر از <see cref="IdentityRules.TimeZoneIdMaxLength"/> هستند.
/// </summary>
public static class SupportedTimeZones
{
    public const string DefaultId = "Asia/Tehran";

    public static IReadOnlyList<TimeZoneOption> All { get; } =
    [
        new("Asia/Tehran", "تهران"),
        new("Asia/Baghdad", "بغداد"),
        new("Asia/Dubai", "دبی"),
        new("Asia/Baku", "باکو"),
        new("Asia/Kabul", "کابل"),
        new("Europe/Istanbul", "استانبول"),
        new("Europe/London", "لندن"),
        new("Europe/Berlin", "برلین"),
        new("America/New_York", "نیویورک"),
        new("America/Los_Angeles", "لس‌آنجلس"),
        new("UTC", "زمان هماهنگ جهانی (UTC)"),
    ];

    public static bool IsSupported(string? timeZoneId) =>
        timeZoneId is not null && All.Any(x => x.Id == timeZoneId);
}
