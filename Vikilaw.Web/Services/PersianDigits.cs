using System.Globalization;

namespace Vikilaw.Web.Services;

public static class PersianDigits
{
    public static string From(int value) =>
        string.Concat(value.ToString(CultureInfo.InvariantCulture).Select(c => c is >= '0' and <= '9'
            ? (char)('\u06F0' + (c - '0'))
            : c));
}
