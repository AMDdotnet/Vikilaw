namespace Vikilaw.Application.Identity.Commands;

public sealed record UpdateLawyerProfileCommand(
    string FirstName,
    string LastName,
    string TimeZoneId);
