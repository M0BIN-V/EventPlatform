namespace Files.Contracts.Features.CreateUpload;

public record CreateUploadRequest(
    string OwnerType,
    string OwnerId,
    string Purpose,
    string FileName,
    string ContentType,
    long Size);