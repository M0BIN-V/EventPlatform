using BuildingBlocks.Application.Contracts;
using Files.Contracts.Errors;
using Files.Contracts.Features.CreateUpload;
using Organizations.Application.Common.Contracts.Persistence;
using Organizations.Application.Common.Validators;

namespace Organizations.Application.Features.ChangeProfilePicture;

public record ChangeProfilePictureRequest(string Slug, string FileName, string ContentType, long Size);

public class ChangeProfilePictureRequestValidator : AbstractValidator<ChangeProfilePictureRequest>
{
    public ChangeProfilePictureRequestValidator()
    {
        RuleFor(x => x.Slug)
            .NotNull()
            .NotEmpty()
            .IsOrganizationSlug();

        RuleFor(x => x.FileName)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.ContentType)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.Size)
            .GreaterThan(0);
    }
}

public union ChangeProfilePictureResponse(
    List<ValidationFailure>,
    OrganizationUnauthorizedError,
    OrganizationNotFoundError);

public class ChangeProfilePictureHandler(
    IHandler<CreateUploadRequest, CreateUploadResponse> fileUploadHandler,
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

        var fileUploadRequest = new CreateUploadRequest(
            "organization",
            org.Id.ToString(),
            "profile-picture",
            request.FileName,
            request.ContentType,
            request.Size);

        var createUploadResult = await fileUploadHandler.HandleAsync(fileUploadRequest, ct);

        

        throw new NotImplementedException();
    }
}