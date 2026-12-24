using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Vikilaw.Application.Identity.Commands;
using Vikilaw.Application.Identity.Queries;
using Vikilaw.Application.Identity.Validators;

namespace Vikilaw.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Validatorها بدون حالت هستند و می‌توانند Singleton باشند.
        services.AddSingleton<IValidator<RegisterLawyerCommand>, RegisterLawyerCommandValidator>();
        services.AddSingleton<IValidator<UpdateLawyerProfileCommand>, UpdateLawyerProfileCommandValidator>();

        // Handlerها به ICurrentLawyer (Scoped) وابسته‌اند.
        services.AddScoped<RegisterLawyerCommandHandler>();
        services.AddScoped<UpdateLawyerProfileCommandHandler>();
        services.AddScoped<GetLawyerProfileQueryHandler>();

        return services;
    }
}
