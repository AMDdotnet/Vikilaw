namespace Vikilaw.Application.Clients.DTOs;

public sealed record ClientData(
    string FirstName,
    string LastName,
    string NationalId,
    string? PhoneNumber,
    string? Email,
    string? Address,
    string? Notes);
