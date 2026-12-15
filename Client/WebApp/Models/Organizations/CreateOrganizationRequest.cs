namespace WebApp.Models.Organizations;

public sealed record CreateOrganizationRequest(string Name, string Slug, string? Description);
