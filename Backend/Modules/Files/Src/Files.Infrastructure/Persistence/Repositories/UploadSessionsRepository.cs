using Files.Application.Common.Contracts.Persistence;
using Files.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Files.Infrastructure.Persistence.Repositories;

public class UploadSessionsRepository(EfFilesDbContext context) : IUploadSessionsRepository
{
    public async Task AddAsync(UploadSession session, CancellationToken ct = default)
    {
        await context.UploadSessions.AddAsync(session, ct);
    }

    public async Task<UploadSession?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await context.UploadSessions.FirstOrDefaultAsync(x => x.Id == id, ct);
    }
}