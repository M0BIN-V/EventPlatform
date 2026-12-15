namespace WebApp.Models.Organizations;

public sealed class GetMyOrganizationsResponse
{
    public List<MyOrganizationSummary> Organizations { get; init; } = [];
}

public sealed class MyOrganizationSummary
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Description { get; init; }
}
