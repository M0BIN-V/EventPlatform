using BuildingBlocks.Application.Contracts;
using Microsoft.AspNetCore.Identity;

namespace Identity.Application.Features.GetCurrentUser;

public sealed record GetCurrentUserRequest;

public sealed record CurrentUserProfileResponse(string? FirstName, string? LastName, string? Email);

public union GetCurrentUserResult(CurrentUserProfileResponse, CurrentUserNotFoundError);

public sealed class GetCurrentUserHandler(
    ICurrentUser currentUser,
    UserManager<User> userManager) : IHandler<GetCurrentUserRequest, GetCurrentUserResult>
{
    public async Task<GetCurrentUserResult> HandleAsync(
        GetCurrentUserRequest request,
        CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(currentUser.Id);

        return user is null
            ? new CurrentUserNotFoundError()
            : new CurrentUserProfileResponse(user.FirstName, user.LastName, user.Email);
    }
}
