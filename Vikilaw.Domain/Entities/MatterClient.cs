namespace Vikilaw.Domain.Entities;

public class MatterClient
{
    public Guid LawyerId { get; set; }
    public Guid MatterId { get; set; }
    public Guid ClientId { get; set; }
    public string? RoleInMatter { get; set; }
    public string? Notes { get; set; }
}
