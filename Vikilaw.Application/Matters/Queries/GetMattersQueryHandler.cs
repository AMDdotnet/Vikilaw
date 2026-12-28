using FluentValidation;
using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Clients;
using Vikilaw.Application.Common;
using Vikilaw.Application.Matters.DTOs;

namespace Vikilaw.Application.Matters.Queries;

public sealed class GetMattersQueryHandler(
    IValidator<GetMattersQuery> validator,
    ICurrentLawyer currentLawyer,
    IMatterStore store,
    ILawyerProfileStore profileStore)
{
    public async Task<Result<PagedResult<MatterListItemDto>>> HandleAsync(
        GetMattersQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var validation = await validator.ValidateAsync(query, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<PagedResult<MatterListItemDto>>.Failure(
                validation.Errors.Select(x => x.ErrorMessage).Distinct());
        }

        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        DateTimeOffset? fromUtc = null;
        DateTimeOffset? toUtcExclusive = null;

        if (query.CreatedFrom is not null || query.CreatedTo is not null)
        {
            var profile = await profileStore.GetAsync(lawyerId, cancellationToken);
            var timeZone = ResolveTimeZone(profile?.TimeZoneId);

            fromUtc = query.CreatedFrom is { } from ? StartOfDayUtc(from, timeZone) : null;
            toUtcExclusive = query.CreatedTo is { } to ? StartOfDayUtc(to.AddDays(1), timeZone) : null;
        }

        var criteria = new MatterSearchCriteria(
            ClientInputNormalizer.NormalizeSearchText(query.SearchText),
            query.Status,
            query.ClientId,
            fromUtc,
            toUtcExclusive,
            query.IncludeArchived);

        var page = await store.SearchAsync(lawyerId, criteria, query.Page, query.PageSize, cancellationToken);

        return Result<PagedResult<MatterListItemDto>>.Success(page);
    }

    private static TimeZoneInfo ResolveTimeZone(string? timeZoneId)
    {
        if (string.IsNullOrWhiteSpace(timeZoneId))
        {
            return TimeZoneInfo.Utc;
        }

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.Utc;
        }
        catch (InvalidTimeZoneException)
        {
            return TimeZoneInfo.Utc;
        }
    }

    private static DateTimeOffset StartOfDayUtc(DateOnly date, TimeZoneInfo timeZone)
    {
        var local = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);

        if (timeZone.IsInvalidTime(local))
        {
            local = local.AddHours(1);
        }

        var utc = TimeZoneInfo.ConvertTimeToUtc(local, timeZone);

        return new DateTimeOffset(utc, TimeSpan.Zero);
    }
}
