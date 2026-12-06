using Files.Domain.Entities;

namespace Files.Application.Common.Contracts.Persistence;

public interface IStoredFilesRepository
{
    Task AddAsync(StoredFile file, CancellationToken ct = default);
    Task<StoredFile?> GetByIdAsync(Guid id, CancellationToken ct = default);
}