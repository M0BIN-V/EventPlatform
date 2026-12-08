using BuildingBlocks.Application.Contracts;
using Files.Application.Common.Contracts.Services;
using Files.Contracts.Features.CreateUpload;
using Files.Domain.Entities;
using Files.Domain.Enums;
using FluentValidation.Results;

namespace Files.Application.Features.CreateUpload;

public class CreateUploadHandler(
    TimeProvider timeProvider,
    IStorageService storage,
    ICurrentUser currentUser,
    IUploadSessionsRepository repo,
    IFilesUnitOfWork unitOfWork,
    IOwnerService ownerService,
    IValidator<CreateUploadSessionRequest> validator) : IHandler<CreateUploadSessionRequest, CreateUploadResponse>
{
    public async Task<CreateUploadResponse> HandleAsync(CreateUploadSessionRequest sessionRequest,
        CancellationToken ct = default)
    {
        // validate sessionRequest 
        var validationResult = await validator.ValidateAsync(sessionRequest, ct);
        if (!validationResult.IsValid) return validationResult.Errors;

        // validate owner 
        var owner = ownerService.GetOwner(sessionRequest.OwnerType);
        if (owner is null) throw new Exception("Invalid owner type");

        // validate purpose 
        var purpose = owner.Purposes.SingleOrDefault(p => p.Id == sessionRequest.Purpose);
        if (purpose is null) throw new Exception("Invalid purpose Id");

        // validate validation policies 
        var policyErrors = ValidatePolicies(purpose.Policy, sessionRequest);
        if (policyErrors.Count != 0) return policyErrors;

        var now = timeProvider.GetUtcNow();

        var fileId = Guid.CreateVersion7();
        var uploadSession = new UploadSession
        {
            Id = Guid.CreateVersion7(),
            FileId = fileId,
            Purpose = sessionRequest.Purpose,
            OwnerId = sessionRequest.OwnerId,
            OwnerType = sessionRequest.OwnerType,
            DeclaredContentType = sessionRequest.ContentType,
            DeclaredSizeBytes = sessionRequest.Size,
            IncomingKey = $"incoming/{fileId}",
            Status = FileStatus.Pending,
            RejectionReason = null,
            CreatedAt = now,
            CreatedByUserId = currentUser.Id,

            // TODO : Read from configuration
            ExpiresAt = now.AddMinutes(5)
        };

        var target = await storage.CreateUploadTargetAsync(
            uploadSession.IncomingKey,
            uploadSession.DeclaredContentType,
            uploadSession.DeclaredSizeBytes,
            uploadSession.ExpiresAt);

        await repo.AddAsync(uploadSession, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return new SuccessCreateUploadResponse(uploadSession.Id, uploadSession.FileId, target.Url, target.ExpiresAtUtc,
            target.RequiredHeaders);
    }

    private static List<ValidationFailure> ValidatePolicies(FilePolicy policy,
        CreateUploadSessionRequest sessionRequest)
    {
        var errors = new List<ValidationFailure>();

        if (policy.MinSize > sessionRequest.Size || sessionRequest.Size > policy.MaxSize)
            errors.Add(new ValidationFailure(nameof(sessionRequest.Size),
                $"The file size must be between {policy.MinSize} and {policy.MaxSize} bytes."));

        if (!policy.ValidContentTypes.Contains(sessionRequest.ContentType))
            errors.Add(new ValidationFailure(nameof(sessionRequest.ContentType),
                "The file content type is not allowed."));

        return errors;
    }
}