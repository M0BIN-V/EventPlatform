using BuildingBlocks.Infrastructure.Abstractions;
using BuildingBlocks.Infrastructure.Extensions;
using Identity.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.DbContext;

public class EfIdentityDbContext(DbContextOptions<EfIdentityDbContext> options)
    : IdentityDbContext<User>(options), IModuleDbContext
{
    public DbSet<RefreshToken> RefreshTokens { get; init; } = null!;

    public static string SchemaName => "identity";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ConfigureDefaults(SchemaName, typeof(EfIdentityDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}