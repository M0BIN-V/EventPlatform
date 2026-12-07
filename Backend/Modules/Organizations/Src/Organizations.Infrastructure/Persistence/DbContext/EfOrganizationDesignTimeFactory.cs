using BuildingBlocks.Infrastructure.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Organizations.Infrastructure.Persistence.DbContext;

public class EfOrganizationDesignTimeFactory : ModuleDbContextDesignTimeFactory<EfOrganizationDbContext>
{
    protected override EfOrganizationDbContext CreateNewInstance(DbContextOptions<EfOrganizationDbContext> options)
    {
        return new EfOrganizationDbContext(options);
    }
}