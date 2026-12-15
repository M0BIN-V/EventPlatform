using Application.UnitTests.Application.Common;
using BuildingBlocks.Application.Contracts;
using Identity.Application.Features.GetCurrentUser;
using Shared.UnitTests.Abstractions;

namespace Application.UnitTests.Application.Features;

public class GetCurrentUserHandlerUnitTests
{
    private const string CurrentUserId = "current-user-id";

    private readonly ICurrentUser _currentUser = For<ICurrentUser>();
    private readonly UserManager<User> _userManager = new FakeUserManagerBuilder().Create();
    private readonly GetCurrentUserHandler _handler;

    public GetCurrentUserHandlerUnitTests()
    {
        _currentUser.Id.Returns(CurrentUserId);
        _handler = new GetCurrentUserHandler(_currentUser, _userManager);
    }

    [Fact]
    public async Task HandleAsync_WhenUserExists_ReturnsUserProfile()
    {
        // Arrange
        var user = new User
        {
            Id = CurrentUserId,
            FirstName = "Ada",
            LastName = "Lovelace",
            Email = "ada.lovelace@example.com"
        };
        _userManager.FindByIdAsync(CurrentUserId)
            .Returns(Task.FromResult<User?>(user));

        // Act
        var result = await _handler.HandleAsync(new GetCurrentUserRequest());

        // Assert
        result.Value.ShouldBeOfType<CurrentUserProfileResponse>();
        var profile = result.Value.As<CurrentUserProfileResponse>();
        profile.FirstName.ShouldBe(user.FirstName);
        profile.LastName.ShouldBe(user.LastName);
        profile.Email.ShouldBe(user.Email);
        await _userManager.Received(1).FindByIdAsync(CurrentUserId);
    }

    [Fact]
    public async Task HandleAsync_WhenUserDoesNotExist_ReturnsCurrentUserNotFoundError()
    {
        // Arrange
        _userManager.FindByIdAsync(CurrentUserId)
            .Returns(Task.FromResult<User?>(null));

        // Act
        var result = await _handler.HandleAsync(new GetCurrentUserRequest());

        // Assert
        result.Value.ShouldBeOfType<CurrentUserNotFoundError>();
        var error = result.Value.As<CurrentUserNotFoundError>();
        error.Id.ShouldBe(nameof(CurrentUserNotFoundError));
        error.Message.ShouldBe("The authenticated user was not found.");
        await _userManager.Received(1).FindByIdAsync(CurrentUserId);
    }
}
