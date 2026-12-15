namespace WebApp.Models.Identity;

public sealed record CurrentUserProfileResponse(string? FirstName, string? LastName, string? Email);
