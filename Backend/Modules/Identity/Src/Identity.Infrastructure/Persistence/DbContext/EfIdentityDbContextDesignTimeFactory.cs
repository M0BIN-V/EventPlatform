using BuildingBlocks.Infrastructure.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.DbContext;

public class EfIdentityDbContextDesignTimeFactory : ModuleDbContextDesignTimeFactory<EfIdentityDbContext>
{
    protected override EfIdentityDbContext CreateNewInstance(DbContextOptions<EfIdentityDbContext> options)
    {
        return new EfIdentityDbContext(options);
    }
}