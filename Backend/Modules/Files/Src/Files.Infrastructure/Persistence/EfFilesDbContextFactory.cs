using BuildingBlocks.Infrastructure.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Files.Infrastructure.Persistence;

public sealed class EfFilesDbContextFactory : ModuleDbContextDesignTimeFactory<EfFilesDbContext>
{
    protected override EfFilesDbContext CreateNewInstance(DbContextOptions<EfFilesDbContext> options)
    {
        return new EfFilesDbContext(options);
    }
}