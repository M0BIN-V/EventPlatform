using Identity.Application.Features.GetCurrentUser;
using Identity.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Shared.IntegrationTests.Abstractions;
using Shared.IntegrationTests.Fixtures;

namespace Identity.IntegrationTests;

[Collection("Integration")]
public class GetCurrentUserTests(IntegrationTestFixture testFixture) : IntegrationTest(testFixture)
{
    [Fact]
    public async Task GetCurrentUser_WhenAuthenticated_ReturnsProfile()
    {
        var user = await AuthenticateClient(
            Client,
            firstName: "Ada",
            lastName: "Lovelace",
            email: "ada.lovelace@example.com");

        var response = await Client.GetAsync("api/identity/me");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var profile = await response.Content.ReadFromJsonAsync<CurrentUserProfileResponse>();
        profile.ShouldNotBeNull();
        profile.FirstName.ShouldBe(user.FirstName);
        profile.LastName.ShouldBe(user.LastName);
        profile.Email.ShouldBe(user.Email);
    }

    [Fact]
    public async Task GetCurrentUser_WhenUnauthenticated_ReturnsUnauthorized()
    {
        var response = await Client.GetAsync("api/identity/me");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetCurrentUser_WhenAccountNoLongerExists_ReturnsNotFoundError()
    {
        var user = await AuthenticateClient(Client);

        await using var scope = TestFixture.WebApiFactory.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var deleteResult = await userManager.DeleteAsync(user);
        deleteResult.Succeeded.ShouldBeTrue();

        var response = await Client.GetAsync("api/identity/me");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        await response.ShouldBeErrorAsync<CurrentUserNotFoundError>(
            id: nameof(CurrentUserNotFoundError),
            message: "The authenticated user was not found.");
    }
}
