namespace Files.Application.Common.Contracts.Persistence;

public interface IStorageService
{
    public Task<UploadTarget> CreateUploadTargetAsync(string key,
        string contentType,
        long contentLength,
        DateTimeOffset expiresAtUtc);
}

public sealed record UploadTarget(
    string Url,
    IReadOnlyDictionary<string, string> RequiredHeaders,
    DateTime ExpiresAtUtc);