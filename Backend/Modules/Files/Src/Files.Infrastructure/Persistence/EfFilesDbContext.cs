using BuildingBlocks.Infrastructure.Abstractions;
using Files.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Files.Infrastructure.Persistence;

public class EfFilesDbContext(DbContextOptions<EfFilesDbContext> options) :
    ModuleDbContext<EfFilesDbContext>(options, "files"), IModuleDbContext
{
    public DbSet<UploadSession> UploadSessions { get; init; }
    public DbSet<StoredFile> StoredFiles { get; init; }
    public static string SchemaName => "files";
}