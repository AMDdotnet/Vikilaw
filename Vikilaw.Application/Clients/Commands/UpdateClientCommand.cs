namespace Vikilaw.Application.Clients.Commands;

public sealed record UpdateClientCommand(
    Guid ClientId,
    string FirstName,
    string LastName,
    string NationalId,
    string? PhoneNumber,
    string? Email,
    string? Address,
    string? Notes) : IClientInput;
