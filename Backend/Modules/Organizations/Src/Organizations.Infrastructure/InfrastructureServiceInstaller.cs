using BuildingBlocks.Infrastructure.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Organizations.Infrastructure.Persistence;
using Organizations.Infrastructure.Persistence.Repositories;

namespace Organizations.Infrastructure;

public static class InfrastructureServiceInstaller
{
    public static IHostApplicationBuilder AddOrganizationModuleInfrastructure(this IHostApplicationBuilder builder)
    {
        builder.AddModuleDbContext<EfOrganizationDbContext>();

        // Register repositories and unit of work
        builder.Services
            .AddScoped<IOrganizationMemberRepository, OrganizationMemberShipRepository>()
            .AddScoped<IOrganizationRepository, OrganizationRepository>()
            .AddScoped<IOrganizationUnitOfWork, OrganizationUnitOfWork>();

        return builder;
    }
}