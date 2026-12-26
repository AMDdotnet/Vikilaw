namespace Vikilaw.Application.Clients.DTOs;

/// <summary>
/// داده‌ی نرمال‌شده و معتبر موکل که به Persistence داده می‌شود.
/// </summary>
public sealed record ClientData(
    string FirstName,
    string LastName,
    string NationalId,
    string? PhoneNumber,
    string? Email,
    string? Address,
    string? Notes);
