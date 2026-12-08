using Files.Contracts.Features.CreateUpload;

namespace Files.Application.Features.CreateUpload;

public class CreateUploadRequestValidator : AbstractValidator<CreateUploadSessionRequest>
{
    public CreateUploadRequestValidator()
    {
        RuleFor(r => r.OwnerId)
            .NotEmpty()
            .NotNull()
            .MaximumLength(256);

        RuleFor(r => r.Purpose)
            .NotEmpty()
            .NotNull()
            .MaximumLength(256);

        RuleFor(r => r.FileName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(256);

        RuleFor(r => r.ContentType)
            .NotEmpty()
            .NotNull()
            .MaximumLength(256);

        RuleFor(r => r.Size)
            .GreaterThan(0);
    }
}