namespace Vikilaw.Application.Abstractions.CurrentUser;

public interface ICurrentLawyer
{
    /// <exception cref="Common.Exceptions.NotAuthenticatedException">User isn't authenticated or the id is invalid.</exception>
    ValueTask<Guid> GetLawyerIdAsync(CancellationToken cancellationToken = default);
}
