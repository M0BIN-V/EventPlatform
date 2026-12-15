namespace Organizations.Application.Features.GetMyOrganizations;

public sealed record GetMyOrganizationsResponse(IReadOnlyList<MyOrganizationSummary> Organizations);

public sealed record MyOrganizationSummary(Guid Id, string Name, string Slug, string? Description);
