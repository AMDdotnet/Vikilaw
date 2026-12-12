using Microsoft.AspNetCore.Identity;

namespace Vikilaw.Domain.Entities;

public class Lawyer : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string TimeZoneId { get; set; } = "UTC";
    public DateTimeOffset CreatedAtUtc { get; set; }
    public bool IsActive { get; set; } = true;
}
