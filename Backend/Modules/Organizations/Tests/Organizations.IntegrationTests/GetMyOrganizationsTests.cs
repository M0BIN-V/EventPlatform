using Organizations.Application.Features.CreateOrganization;
using Organizations.Application.Features.GetMyOrganizations;
using Shared.IntegrationTests.Abstractions;
using Shared.IntegrationTests.Fixtures;
using Organizations.Infrastructure.Persistence.DbContext;

namespace Organizations.IntegrationTests;

[Collection("Integration")]
public class GetMyOrganizationsTests(IntegrationTestFixture testFixture)
    : IntegrationTest<EfOrganizationDbContext>(testFixture)
{
    [Fact]
    public async Task GetMyOrganizations_WhenUserIsNotAuthenticated_ShouldReturnUnauthorized()
    {
        var response = await Client.GetAsync("/api/organizations/mine");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetMyOrganizations_WhenUserHasCreatedOrganizations_ShouldReturnOnlyTheirOrganizations()
    {
        await AuthenticateClient(Client);

        var ownOrganization = new CreateOrganizationRequest(
            "My Organization",
            "my-organization",
            "Created by the current user");
        var ownOrganizationResponse = await Client.CreateOrganizationAsync(ownOrganization);
        ownOrganizationResponse.StatusCode.ShouldBe(HttpStatusCode.Created);

        using var otherUserClient = TestFixture.CreateClient();
        await AuthenticateClient(
            otherUserClient,
            firstName: "other",
            lastName: "user",
            email: "other-user@email.com");

        var otherOrganization = new CreateOrganizationRequest(
            "Other Organization",
            "other-organization",
            "Created by a different user");
        var otherOrganizationResponse = await otherUserClient.CreateOrganizationAsync(otherOrganization);
        otherOrganizationResponse.StatusCode.ShouldBe(HttpStatusCode.Created);

        var response = await Client.GetAsync("/api/organizations/mine");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<GetMyOrganizationsResponse>();
        result.ShouldNotBeNull();
        result.Organizations.Count.ShouldBe(1);
        result.Organizations.Single().Slug.ShouldBe(ownOrganization.Slug);
    }
}
