using Vikilaw.Application.Common;
using Vikilaw.Application.Identity.Commands;

namespace Vikilaw.Application.Abstractions.Security;

public interface ILawyerRegistrar
{
    Task<Result<Guid>> RegisterAsync(RegisterLawyerCommand command, CancellationToken cancellationToken = default);
}
