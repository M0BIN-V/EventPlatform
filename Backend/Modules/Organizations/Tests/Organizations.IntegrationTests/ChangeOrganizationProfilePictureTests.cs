using System.Net.Http.Json;
using Files.Contracts.Features.CreateUpload;
using Microsoft.EntityFrameworkCore;
using Organizations.Application.Features.CreateOrganization;
using Organizations.Infrastructure.Persistence.DbContext;
using Shared.IntegrationTests.Abstractions;
using Shared.IntegrationTests.Fixtures;

namespace Organizations.IntegrationTests;

[Collection("Integration")]
public class ChangeOrganizationProfilePictureTests(IntegrationTestFixture testFixture)
    : IntegrationTest<EfOrganizationDbContext>(testFixture)
{
    [Fact]
    public async Task ChangeOrganizationProfilePicture_WhenUserIsOrganizationOwner_ShouldCreateUploadSession()
    {
        const string slug = "test-organization";
        await CreateOrganizationAsOwnerAsync(slug);

        var response = await Client.PostAsJsonAsync(
            $"/api/organizations/{slug}/profile-picture",
            new { ContentType = "image/png", Size = 1024 });

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var uploadSession = await response.Content.ReadFromJsonAsync<SuccessCreateUploadResponse>();
        uploadSession.ShouldNotBeNull();
        uploadSession.FileId.ShouldNotBe(Guid.Empty);

        var organization = await DbContext.Organizations.SingleAsync(x => x.Slug == slug);
        organization.PendingFileId.ShouldBe(uploadSession.FileId);
    }

    [Fact]
    public async Task ChangeOrganizationProfilePicture_WhenFileIsTooSmall_ShouldReturnBadRequest()
    {
        const string slug = "test-organization";
        await CreateOrganizationAsOwnerAsync(slug);

        var response = await Client.PostAsJsonAsync(
            $"/api/organizations/{slug}/profile-picture",
            new { ContentType = "image/png", Size = 1023 });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        await ShouldNotSetPendingProfilePictureAsync(slug);
    }

    [Fact]
    public async Task ChangeOrganizationProfilePicture_WhenFileIsTooLarge_ShouldReturnBadRequest()
    {
        const string slug = "test-organization";
        await CreateOrganizationAsOwnerAsync(slug);

        var response = await Client.PostAsJsonAsync(
            $"/api/organizations/{slug}/profile-picture",
            new { ContentType = "image/png", Size = 5_242_881 });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        await ShouldNotSetPendingProfilePictureAsync(slug);
    }

    [Fact]
    public async Task ChangeOrganizationProfilePicture_WhenContentTypeIsUnsupported_ShouldReturnBadRequest()
    {
        const string slug = "test-organization";
        await CreateOrganizationAsOwnerAsync(slug);

        var response = await Client.PostAsJsonAsync(
            $"/api/organizations/{slug}/profile-picture",
            new { ContentType = "application/pdf", Size = 1024 });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        await ShouldNotSetPendingProfilePictureAsync(slug);
    }

    [Fact]
    public async Task ChangeOrganizationProfilePicture_WhenOrganizationDoesNotExist_ShouldReturnNotFound()
    {
        await AuthenticateClient(Client);

        const string slug = "missing-organization";
        var response = await Client.PostAsJsonAsync(
            $"/api/organizations/{slug}/profile-picture",
            new { ContentType = "image/png", Size = 1024 });

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await DbContext.Organizations.AnyAsync()).ShouldBeFalse();
    }

    [Fact]
    public async Task ChangeOrganizationProfilePicture_WhenUserIsNotOrganizationOwner_ShouldReturnForbidden()
    {
        const string slug = "test-organization";
        await CreateOrganizationAsOwnerAsync(slug);
        await AuthenticateClient(Client, firstName: "other", lastName: "user", email: "other-user@email.com");

        var response = await Client.PostAsJsonAsync(
            $"/api/organizations/{slug}/profile-picture",
            new { ContentType = "image/png", Size = 1024 });

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        await ShouldNotSetPendingProfilePictureAsync(slug);
    }

    private async Task CreateOrganizationAsOwnerAsync(string slug)
    {
        await AuthenticateClient(Client);

        var createOrganizationResponse = await Client.CreateOrganizationAsync(
            new CreateOrganizationRequest("Test Organization", slug, "A test organization"));
        createOrganizationResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    private async Task ShouldNotSetPendingProfilePictureAsync(string slug)
    {
        var organization = await DbContext.Organizations.SingleAsync(x => x.Slug == slug);
        organization.PendingFileId.ShouldBeNull();
    }
}
