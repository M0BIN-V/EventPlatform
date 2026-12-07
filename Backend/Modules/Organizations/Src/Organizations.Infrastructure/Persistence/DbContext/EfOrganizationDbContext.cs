using BuildingBlocks.Infrastructure.Abstractions;
using Microsoft.EntityFrameworkCore;
using Organizations.Domain.Entities;

namespace Organizations.Infrastructure.Persistence.DbContext;

public class EfOrganizationDbContext(DbContextOptions<EfOrganizationDbContext> options) :
    ModuleDbContext<EfOrganizationDbContext>(options, "organization"), IModuleDbContext
{
    public DbSet<Organization> Organizations { get; init; }
    public DbSet<OrganizationMemberShip> OrganizationMemberShips { get; init; }
    public static string SchemaName => "organization";
}