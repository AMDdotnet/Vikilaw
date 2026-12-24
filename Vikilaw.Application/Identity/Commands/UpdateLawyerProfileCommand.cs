namespace Vikilaw.Application.Identity.Commands;

/// <summary>
/// عمداً فیلد LawyerId ندارد؛ وکیل هدف همیشه وکیل احراز هویت‌شده‌ی جاری است.
/// </summary>
public sealed record UpdateLawyerProfileCommand(
    string FirstName,
    string LastName,
    string TimeZoneId);
