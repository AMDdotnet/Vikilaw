namespace Vikilaw.Application.Clients.DTOs;

public sealed record ClientDetailsDto(
    Guid Id,
    string FirstName,
    string LastName,
    string NationalId,
    string? PhoneNumber,
    string? Email,
    string? Address,
    string? Notes,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc,
    DateTimeOffset? ArchivedAtUtc)
{
    public bool IsArchived => ArchivedAtUtc is not null;
}
