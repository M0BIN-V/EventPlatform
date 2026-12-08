using BuildingBlocks.Application.Contracts;
using Files.Contracts.Features.CreateUpload;
using Organizations.Application.Common.Contracts.Persistence;
using Organizations.Application.Common.Validators;

namespace Organizations.Application.Features.ChangeProfilePicture;

public record ChangeProfilePictureRequest(string Slug, string ContentType, long Size);

public class ChangeProfilePictureRequestValidator : AbstractValidator<ChangeProfilePictureRequest>
{
    public ChangeProfilePictureRequestValidator()
    {
        RuleFor(x => x.Slug)
            .NotEmpty()
            .IsOrganizationSlug();

        RuleFor(x => x.ContentType)
            .NotEmpty();

        RuleFor(x => x.Size)
            .GreaterThan(0);
    }
}

public union ChangeProfilePictureResponse(
    SuccessCreateUploadResponse,
    List<ValidationFailure>,
    OrganizationUnauthorizedError,
    OrganizationNotFoundError);

public class ChangeProfilePictureHandler(
    IOrganizationUnitOfWork uow,
    IHandler<CreateUploadSessionRequest, CreateUploadResponse> fileUploadHandler,
    ICurrentUser currentUser,
    IOrganizationRepository orgRepo,
    IValidator<ChangeProfilePictureRequest> validator
) : IHandler<ChangeProfilePictureRequest, ChangeProfilePictureResponse>
{
    public async Task<ChangeProfilePictureResponse> HandleAsync(ChangeProfilePictureRequest request,
        CancellationToken ct = default)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid) return validationResult.Errors;

        var org = await orgRepo.GetBySlugAsync(request.Slug, ct);
        if (org is null) return new OrganizationNotFoundError(request.Slug);

        if (org.CreatorUserId != currentUser.Id) return new OrganizationUnauthorizedError();

        var fileUploadRequest = new CreateUploadSessionRequest(
            "organization",
            org.Id.ToString(),
            "profile-picture",
            request.ContentType,
            request.Size);

        var result = await fileUploadHandler.HandleAsync(fileUploadRequest, ct);

        switch (result)
        {
            case List<ValidationFailure> f: return f;

            case SuccessCreateUploadResponse r:
                org.PendingFileId = r.FileId;
                orgRepo.Update(org);
                await uow.SaveChangesAsync(ct);
                return r;

            default:
                throw new InvalidOperationException("Unexpected result from file upload handler");
        }
    }
}