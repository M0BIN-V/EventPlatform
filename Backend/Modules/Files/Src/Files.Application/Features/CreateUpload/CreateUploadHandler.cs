using BuildingBlocks.Application.Contracts;
using Files.Application.Common.Contracts.Services;
using Files.Contracts.Errors;
using Files.Contracts.Features.CreateUpload;
using Files.Domain.Entities;
using Files.Domain.Enums;

namespace Files.Application.Features.CreateUpload;

public class CreateUploadHandler(
    TimeProvider timeProvider,
    IStorageService storage,
    ICurrentUser currentUser,
    IUploadSessionsRepository repo,
    IFilesUnitOfWork unitOfWork,
    IOwnerService ownerService,
    IValidator<CreateUploadRequest> validator) : IHandler<CreateUploadRequest, CreateUploadResponse>
{
    public async Task<CreateUploadResponse> HandleAsync(CreateUploadRequest request,
        CancellationToken ct = default)
    {
        // validate request 
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid) return validationResult.Errors;

        // validate owner 
        var owner = ownerService.GetOwner(request.OwnerId);
        if (owner is null) return new InvalidOwnerError();

        // validate purpose 
        var purpose = owner.Purposes.SingleOrDefault(p => p.Id == request.Purpose);
        if (purpose is null) return new InvalidPurposeError();

        // validate validation policies 
        var policyErrors = ValidatePolicies(purpose.Policy, request);
        if (policyErrors.Count != 0) return policyErrors;

        var fileId = Guid.CreateVersion7();
        var uploadSession = new UploadSession
        {
            Id = Guid.CreateVersion7(),
            FileId = fileId,
            Purpose = request.Purpose,
            OwnerId = request.OwnerId,
            OwnerType = request.OwnerType,
            DeclaredContentType = request.ContentType,
            DeclaredSizeBytes = request.Size,
            IncomingKey = $"incoming/{fileId}",
            Status = FileStatus.Pending,
            RejectionReason = null,
            CreatedAt = timeProvider.GetUtcNow(),
            CreatedByUserId = currentUser.Id,
            
            // TODO : Read from configuration
            ExpiresAt = timeProvider.GetUtcNow().AddMinutes(5)
        };

        var target = await storage.CreateUploadTargetAsync(
            uploadSession.IncomingKey,
            uploadSession.DeclaredContentType,
            uploadSession.DeclaredSizeBytes,
            uploadSession.ExpiresAt);

        await repo.AddAsync(uploadSession, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return new SuccessCreateUploadResponse(uploadSession.Id, target.Url, target.ExpiresAtUtc,
            target.RequiredHeaders);
    }

    private static List<PolicyValidationError> ValidatePolicies(FilePolicy policy, CreateUploadRequest request)
    {
        var errors = new List<PolicyValidationError>();

        if (policy.MaxSize >= request.Size && request.Size >= policy.MinSize)
            errors.Add(new PolicyValidationError("The file size is not within the allowed range."));

        if (!policy.ValidContentTypes.Contains(request.ContentType))
            errors.Add(new PolicyValidationError("The file content type is not allowed."));

        return errors;
    }
}