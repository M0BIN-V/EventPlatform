using BuildingBlocks.Infrastructure.Extensions;
using Files.Application.Common.Contracts.Persistence;
using Files.Application.Common.Contracts.Services;
using Files.Infrastructure.Persistence;
using Files.Infrastructure.Persistence.Repositories;
using Files.Infrastructure.ServiceInstallers;
using Files.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Files.Infrastructure;

public static class InfrastructureServiceInstaller
{
    public static IHostApplicationBuilder AddFilesModuleInfrastructure(this IHostApplicationBuilder builder)
    {
        builder.AddModuleDbContext<EfFilesDbContext>();

        builder.Services
            .AddScoped<IUploadSessionsRepository, UploadSessionsRepository>()
            .AddScoped<IStoredFilesRepository, StoredFilesRepository>()
            .AddScoped<IFilesUnitOfWork, FilesUnitOfWork>()
            .AddSingleton<IOwnerService, ConfigurationOwnerService>();

        builder.AddS3Storage("event-platform-s3");


        return builder;
    }
}