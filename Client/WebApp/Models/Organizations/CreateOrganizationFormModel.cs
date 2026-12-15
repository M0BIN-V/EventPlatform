using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Organizations;

public sealed class CreateOrganizationFormModel
{
    [Required(ErrorMessage = "Organization name is required.")]
    [MaxLength(256, ErrorMessage = "Organization name must be 256 characters or fewer.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Organization slug is required.")]
    [RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "Use lowercase letters, numbers, and hyphens only.")]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Description must be 500 characters or fewer.")]
    public string? Description { get; set; }
}
