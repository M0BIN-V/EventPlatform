using BuildingBlocks.Infrastructure.Abstractions;
using BuildingBlocks.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Shared.IntegrationTests.Extensions;

public static class DbHelpers
{
    public static DbContextOptions<TContext> ConfigureOptions<TContext>(string dbConnectionString)
        where TContext : DbContext, IModuleDbContext
    {
        var optionsBuilder = new DbContextOptionsBuilder<TContext>()
            .UseNpgsql(dbConnectionString);

        optionsBuilder.SetupModuleDbContext<TContext>();

        return optionsBuilder.Options;
    }
}