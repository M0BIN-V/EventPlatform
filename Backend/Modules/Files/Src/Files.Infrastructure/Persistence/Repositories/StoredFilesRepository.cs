using Files.Application.Common.Contracts.Persistence;
using Files.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Files.Infrastructure.Persistence.Repositories;

public class StoredFilesRepository(EfFilesDbContext context) : IStoredFilesRepository
{
    public async Task AddAsync(StoredFile file, CancellationToken ct = default)
    {
        await context.StoredFiles.AddAsync(file, ct);
    }

    public async Task<StoredFile?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await context.StoredFiles.FirstOrDefaultAsync(x => x.Id == id, ct);
    }
}