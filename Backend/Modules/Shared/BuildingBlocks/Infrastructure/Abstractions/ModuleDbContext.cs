using BuildingBlocks.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Infrastructure.Abstractions;

public interface IModuleDbContext
{
    static abstract string SchemaName { get; }
}

public abstract class ModuleDbContext<TDbContext>(DbContextOptions<TDbContext> options, string schemaName)
    : DbContext(options)
    where TDbContext : DbContext, IModuleDbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ConfigureDefaults(schemaName, typeof(TDbContext).Assembly);
    }
}