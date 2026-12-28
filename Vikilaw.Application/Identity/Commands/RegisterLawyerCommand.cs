namespace Vikilaw.Application.Identity.Commands;

public sealed record RegisterLawyerCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string TimeZoneId)
{
    public override string ToString() => nameof(RegisterLawyerCommand);
}
