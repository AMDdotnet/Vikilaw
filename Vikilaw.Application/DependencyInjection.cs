using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Vikilaw.Application.Clients.Commands;
using Vikilaw.Application.Clients.Queries;
using Vikilaw.Application.Clients.Validators;
using Vikilaw.Application.Identity.Commands;
using Vikilaw.Application.Identity.Queries;
using Vikilaw.Application.Identity.Validators;

namespace Vikilaw.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IValidator<RegisterLawyerCommand>, RegisterLawyerCommandValidator>();
        services.AddSingleton<IValidator<UpdateLawyerProfileCommand>, UpdateLawyerProfileCommandValidator>();

        services.AddSingleton<IValidator<CreateClientCommand>, CreateClientCommandValidator>();
        services.AddSingleton<IValidator<UpdateClientCommand>, UpdateClientCommandValidator>();
        services.AddSingleton<IValidator<GetClientsQuery>, GetClientsQueryValidator>();

        services.AddScoped<RegisterLawyerCommandHandler>();
        services.AddScoped<UpdateLawyerProfileCommandHandler>();
        services.AddScoped<GetLawyerProfileQueryHandler>();

        services.AddScoped<CreateClientCommandHandler>();
        services.AddScoped<UpdateClientCommandHandler>();
        services.AddScoped<ArchiveClientCommandHandler>();
        services.AddScoped<GetClientByIdQueryHandler>();
        services.AddScoped<GetClientsQueryHandler>();

        return services;
    }
}
