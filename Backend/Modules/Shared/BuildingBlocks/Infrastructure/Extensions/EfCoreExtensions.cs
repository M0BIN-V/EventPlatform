using System.Reflection;
using BuildingBlocks.Infrastructure.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace BuildingBlocks.Infrastructure.Extensions;

public static class EfCoreExtensions
{
    public static ModelBuilder ConfigureDefaults(this ModelBuilder modelBuilder, string moduleName,
        Assembly moduleAssembly)
    {
        return modelBuilder
            .HasDefaultSchema(moduleName)
            .ApplyConfigurationsFromAssembly(moduleAssembly);
    }

    public static void SetupModuleDbContext<TDbContext>(
        this DbContextOptionsBuilder options, string? connectionString = null)
        where TDbContext : DbContext, IModuleDbContext
    {
        if (connectionString != null)
            options.UseCamelCaseNamingConvention()
                .UseNpgsql(connectionString, npgOpt => npgOpt
                    .MigrationsHistoryTable("__EFMigrationsHistory", TDbContext.SchemaName));
        else
            options.UseCamelCaseNamingConvention()
                .UseNpgsql(npgOpt => npgOpt
                    .MigrationsHistoryTable("__EFMigrationsHistory", TDbContext.SchemaName));
    }

    public static IHostApplicationBuilder AddModuleDbContext<TDbContext>(this IHostApplicationBuilder builder)
        where TDbContext : DbContext, IModuleDbContext
    {
        builder.AddNpgsqlDbContext<TDbContext>(
            "event-platform-db",
            null,
            opt =>
            {
                opt.SetupModuleDbContext<TDbContext>();
            });

        return builder;
    }
}