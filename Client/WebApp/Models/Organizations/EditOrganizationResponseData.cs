namespace WebApp.Models.Organizations;

public sealed class EditOrganizationResponseData
{
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Description { get; init; }
}
