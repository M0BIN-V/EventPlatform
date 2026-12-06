using BuildingBlocks.Domain.Entities;
using Files.Domain.Enums;

namespace Files.Domain.Entities;

public class StoredFile : EntityBase
{
    public required string OwnerUserId { get; init; }
    public required string ObjectKey { get; init; }
    public required string ContentType { get; init; }
    public required string FileName { get; init; }
    public required long SizeBytes { get; init; }
    public required string OwnerType { get; init; }
    public required string OwnerId { get; init; }
    public required string Purpose { get; init; }
    public FileStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
    public bool IsPrivate { get; init; }
}