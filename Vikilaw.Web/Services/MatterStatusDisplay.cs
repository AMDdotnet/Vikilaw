using Vikilaw.Domain.Enums;

namespace Vikilaw.Web.Services;

public static class MatterStatusDisplay
{
    public static IReadOnlyList<MatterStatus> All { get; } =
    [
        MatterStatus.Active,
        MatterStatus.OnHold,
        MatterStatus.Closed,
    ];

    public static string ToPersian(MatterStatus status) => status switch
    {
        MatterStatus.Active => "فعال",
        MatterStatus.OnHold => "در انتظار",
        MatterStatus.Closed => "مختومه",
        _ => status.ToString(),
    };

    public static string BadgeClass(MatterStatus status) => status switch
    {
        MatterStatus.Active => "text-bg-success",
        MatterStatus.OnHold => "text-bg-warning",
        MatterStatus.Closed => "text-bg-secondary",
        _ => "text-bg-light",
    };
}
