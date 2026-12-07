using BuildingBlocks.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BuildingBlocks.Infrastructure.Abstractions;

public abstract class ModuleDbContextDesignTimeFactory<TDbContext> : IDesignTimeDbContextFactory<TDbContext>
    where TDbContext : DbContext, IModuleDbContext
{
    public TDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TDbContext>();

        optionsBuilder.SetupModuleDbContext<TDbContext>();

        return CreateNewInstance(optionsBuilder.Options);
    }

    protected abstract TDbContext CreateNewInstance(DbContextOptions<TDbContext> options);
}