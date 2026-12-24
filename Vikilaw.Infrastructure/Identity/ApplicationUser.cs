using Microsoft.AspNetCore.Identity;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public Lawyer Lawyer { get; set; } = null!;
    }
}
