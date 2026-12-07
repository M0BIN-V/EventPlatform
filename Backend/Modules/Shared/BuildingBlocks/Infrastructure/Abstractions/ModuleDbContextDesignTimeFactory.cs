using BuildingBlocks.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace BuildingBlocks.Infrastructure.Abstractions;

public abstract class ModuleDbContextDesignTimeFactory<TDbContext> : IDesignTimeDbContextFactory<TDbContext>
    where TDbContext : DbContext, IModuleDbContext
{
    public TDbContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .Build();

        var connectionString = config.GetConnectionString("event-platform-db");

        var optionsBuilder = new DbContextOptionsBuilder<TDbContext>();
        optionsBuilder.SetupModuleDbContext<TDbContext>(connectionString);

        return CreateNewInstance(optionsBuilder.Options);
    }

    protected abstract TDbContext CreateNewInstance(DbContextOptions<TDbContext> options);
}