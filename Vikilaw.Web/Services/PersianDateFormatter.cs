using System.Globalization;
using Vikilaw.Application.Identity.Queries;

namespace Vikilaw.Web.Services;

/// <remarks>
/// PersianCalendar در .NET در برخی تاریخ‌ها ممکن است یک روز اختلاف داشته باشد؛
/// این موضوع در فاز تقویم و رویدادها دوباره بررسی می‌شود.
/// </remarks>
public sealed class PersianDateFormatter(GetLawyerProfileQueryHandler getLawyerProfile)
{
    private static readonly PersianCalendar Calendar = new();

    private TimeZoneInfo timeZone = TimeZoneInfo.Utc;
    private bool loaded;

    public async Task EnsureLoadedAsync(CancellationToken cancellationToken = default)
    {
        if (loaded)
        {
            return;
        }

        var result = await getLawyerProfile.HandleAsync(cancellationToken);

        if (result.Succeeded && result.Value is { } profile)
        {
            timeZone = ResolveTimeZone(profile.TimeZoneId);
        }

        loaded = true;
    }

    public string Format(DateTimeOffset value)
    {
        var local = TimeZoneInfo.ConvertTime(value, timeZone).DateTime;

        string text;

        try
        {
            text = string.Create(
                CultureInfo.InvariantCulture,
                $"{Calendar.GetYear(local):0000}/{Calendar.GetMonth(local):00}/{Calendar.GetDayOfMonth(local):00} {local:HH:mm}");
        }
        catch (ArgumentOutOfRangeException)
        {
            text = local.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        }

        return ToPersianDigits(text);
    }

    public string? Format(DateTimeOffset? value) => value is null ? null : Format(value.Value);

    private static TimeZoneInfo ResolveTimeZone(string timeZoneId)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.Utc;
        }
        catch (InvalidTimeZoneException)
        {
            return TimeZoneInfo.Utc;
        }
    }

    private static string ToPersianDigits(string value)
    {
        var characters = value.ToCharArray();

        for (var i = 0; i < characters.Length; i++)
        {
            if (characters[i] is >= '0' and <= '9')
            {
                characters[i] = (char)('\u06F0' + (characters[i] - '0'));
            }
        }

        return new string(characters);
    }
}
