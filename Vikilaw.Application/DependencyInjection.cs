using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Vikilaw.Application.Clients.Commands;
using Vikilaw.Application.Clients.Queries;
using Vikilaw.Application.Clients.Validators;
using Vikilaw.Application.Documents.Commands;
using Vikilaw.Application.Documents.Queries;
using Vikilaw.Application.Identity.Commands;
using Vikilaw.Application.Matters.Commands;
using Vikilaw.Application.Matters.Queries;
using Vikilaw.Application.Matters.Validators;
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

        services.AddSingleton<IValidator<CreateMatterCommand>, CreateMatterCommandValidator>();
        services.AddSingleton<IValidator<UpdateMatterCommand>, UpdateMatterCommandValidator>();
        services.AddSingleton<IValidator<GetMattersQuery>, GetMattersQueryValidator>();

        services.AddScoped<RegisterLawyerCommandHandler>();
        services.AddScoped<UpdateLawyerProfileCommandHandler>();
        services.AddScoped<GetLawyerProfileQueryHandler>();

        services.AddScoped<CreateClientCommandHandler>();
        services.AddScoped<UpdateClientCommandHandler>();
        services.AddScoped<ArchiveClientCommandHandler>();
        services.AddScoped<GetClientByIdQueryHandler>();
        services.AddScoped<GetClientsQueryHandler>();

        services.AddScoped<CreateMatterCommandHandler>();
        services.AddScoped<UpdateMatterCommandHandler>();
        services.AddScoped<ArchiveMatterCommandHandler>();
        services.AddScoped<UnarchiveMatterCommandHandler>();
        services.AddScoped<GetMatterByIdQueryHandler>();
        services.AddScoped<GetMattersQueryHandler>();

        services.AddScoped<UploadDocumentCommandHandler>();
        services.AddScoped<UpdateDocumentDescriptionCommandHandler>();
        services.AddScoped<DeleteDocumentCommandHandler>();
        services.AddScoped<GetMatterDocumentsQueryHandler>();
        services.AddScoped<GetDocumentDownloadQueryHandler>();

        return services;
    }
}
