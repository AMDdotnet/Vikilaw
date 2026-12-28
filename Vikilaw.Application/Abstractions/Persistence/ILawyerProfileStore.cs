using Vikilaw.Application.Identity.DTOs;

namespace Vikilaw.Application.Abstractions.Persistence;

public interface ILawyerProfileStore
{
    Task<LawyerProfileDto?> GetAsync(Guid lawyerId, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        Guid lawyerId,
        string firstName,
        string lastName,
        string timeZoneId,
        CancellationToken cancellationToken = default);
}
