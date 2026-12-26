using Microsoft.EntityFrameworkCore;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Identity.DTOs;

namespace Vikilaw.Infrastructure.Persistence;

/// <summary>
/// هر عملیات یک DbContext کوتاه‌عمر از Factory می‌سازد (قانون بخش ۱۰ مستند Instructions).
/// </summary>
internal sealed class LawyerProfileStore(IDbContextFactory<AppDbContext> dbContextFactory) : ILawyerProfileStore
{
    public async Task<LawyerProfileDto?> GetAsync(Guid lawyerId, CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await dbContext.Lawyers
            .AsNoTracking()
            .Where(x => x.Id == lawyerId)
            .Select(x => new LawyerProfileDto(x.FirstName, x.LastName, x.TimeZoneId))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(
        Guid lawyerId,
        string firstName,
        string lastName,
        string timeZoneId,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var affectedRows = await dbContext.Lawyers
            .Where(x => x.Id == lawyerId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(x => x.FirstName, firstName)
                    .SetProperty(x => x.LastName, lastName)
                    .SetProperty(x => x.TimeZoneId, timeZoneId),
                cancellationToken);

        return affectedRows > 0;
    }
}
