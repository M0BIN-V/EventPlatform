using BuildingBlocks.Domain.Entities;
using Files.Domain.Enums;

namespace Files.Domain.Entities;

public class UploadSession : EntityBase
{
    public required Guid FileId { get; init; }
    public required string CreatedByUserId { get; init; }
    public required string Purpose { get; init; }
    public required string OwnerType { get; init; }
    public required string OwnerId { get; init; }
    public required string DeclaredContentType { get; init; }
    public required long DeclaredSizeBytes { get; init; }
    public required string IncomingKey { get; init; }
    public required FileStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public required DateTimeOffset ExpiresAt { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}