using Files.Domain.Entities;

namespace Files.Application.Common.Contracts.Persistence;

public interface IUploadSessionsRepository
{
    Task AddAsync(UploadSession session, CancellationToken ct = default);
    Task<UploadSession?> GetByIdAsync(Guid id, CancellationToken ct = default);
}