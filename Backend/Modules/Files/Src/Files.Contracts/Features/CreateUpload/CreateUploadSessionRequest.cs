namespace Files.Contracts.Features.CreateUpload;

public record CreateUploadSessionRequest(
    string OwnerType,
    string OwnerId,
    string Purpose,
    string ContentType,
    long Size);