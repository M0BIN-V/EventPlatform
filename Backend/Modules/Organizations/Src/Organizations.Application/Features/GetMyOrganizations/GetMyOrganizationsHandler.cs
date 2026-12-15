using BuildingBlocks.Application.Contracts;
using Organizations.Application.Common.Contracts.Persistence;

namespace Organizations.Application.Features.GetMyOrganizations;

public sealed class GetMyOrganizationsHandler(
    IOrganizationRepository organizationsRepo,
    ICurrentUser currentUser) : IHandler<GetMyOrganizationsRequest, GetMyOrganizationsResponse>
{
    public async Task<GetMyOrganizationsResponse> HandleAsync(
        GetMyOrganizationsRequest request,
        CancellationToken ct = default)
    {
        var organizations = await organizationsRepo.GetCreatedByUserAsync(currentUser.Id, ct);
        var summaries = organizations
            .Select(organization =>
                new MyOrganizationSummary(organization.Id, organization.Name, organization.Slug, organization.Description))
            .ToList();

        return new GetMyOrganizationsResponse(summaries);
    }
}
