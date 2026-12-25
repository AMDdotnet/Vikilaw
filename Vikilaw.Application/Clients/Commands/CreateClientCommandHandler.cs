using FluentValidation;
using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;
using Vikilaw.Application.Common.Exceptions;

namespace Vikilaw.Application.Clients.Commands;

public sealed class CreateClientCommandHandler(
    IValidator<CreateClientCommand> validator,
    ICurrentLawyer currentLawyer,
    IClientStore store,
    TimeProvider timeProvider)
{
    public async Task<Result<Guid>> HandleAsync(
        CreateClientCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<Guid>.Failure(validation.Errors.Select(x => x.ErrorMessage).Distinct());
        }

        var data = ClientInputNormalizer.ToData(command);
        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        try
        {
            // تکراری‌بودن کد ملی فقط با Unique Index دیتابیس تشخیص داده می‌شود؛
            // بررسی جداگانه پیش از ذخیره در شرایط رقابتی (دو درخواست همزمان) قابل اتکا نیست.
            var clientId = await store.AddAsync(lawyerId, data, timeProvider.GetUtcNow(), cancellationToken);

            return Result<Guid>.Success(clientId);
        }
        catch (DuplicateNationalIdException)
        {
            return Result<Guid>.Failure(ClientMessages.DuplicateNationalId);
        }
    }
}
