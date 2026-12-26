namespace Vikilaw.Application.Clients.DTOs;

public sealed record ClientListItemDto(
    Guid Id,
    string FirstName,
    string LastName,
    string NationalId,
    string? PhoneNumber,
    DateTimeOffset CreatedAtUtc,
    bool IsArchived);
