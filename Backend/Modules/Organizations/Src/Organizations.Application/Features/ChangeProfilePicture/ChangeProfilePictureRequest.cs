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