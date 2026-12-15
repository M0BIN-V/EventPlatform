using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Identity;

public sealed class RegisterFormModel
{
    [MaxLength(50, ErrorMessage = "First name must be 50 characters or fewer.")]
    public string? FirstName { get; set; }

    [MaxLength(50, ErrorMessage = "Last name must be 50 characters or fewer.")]
    public string? LastName { get; set; }

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    public string Password { get; set; } = string.Empty;
}
