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

    public static DbContextOptionsBuilder SetupModuleDbContext<TDbContext>(
        this DbContextOptionsBuilder options)
        where TDbContext : DbContext, IModuleDbContext
    {
        return options.UseCamelCaseNamingConvention()
            .UseNpgsql(npgOpt => npgOpt
                .MigrationsHistoryTable("__EFMigrationsHistory", TDbContext.SchemaName));
    }

    public static IHostApplicationBuilder AddModuleDbContext<TDbContext>(this IHostApplicationBuilder builder)
        where TDbContext : DbContext, IModuleDbContext
    {
        builder.AddNpgsqlDbContext<TDbContext>(
            "event-platform-db",
            null,
            opt => opt.SetupModuleDbContext<TDbContext>());

        return builder;
    }
}