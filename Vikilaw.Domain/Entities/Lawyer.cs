namespace Vikilaw.Domain.Entities;

public class Lawyer
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string TimeZoneId { get; set; } = "UTC";
    public DateTimeOffset CreatedAtUtc { get; set; }
    public bool IsActive { get; set; } = true;
}
