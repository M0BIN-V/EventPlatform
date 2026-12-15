using Identity.Application.Features.ConfirmEmail;
using Identity.Application.Features.GetCurrentUser;
using Identity.Application.Features.Login;
using Identity.Application.Features.Logout;
using Identity.Application.Features.Refresh;
using Identity.Application.Features.Register;
using ValidationProblem = Microsoft.AspNetCore.Http.HttpResults.ValidationProblem;

namespace Identity.Presentation;

public static class IdentityEndpointExtensions
{
    private static async Task<Results<Ok, BadRequest<EmailOrConfirmationTokenIsNotValidError>, ValidationProblem>>
        ConfirmEmail(
            [FromServices] IHandler<ConfirmEmailRequest, ConfirmEmailResponse> handler,
            [FromQuery] string email,
            [FromQuery] string token)
    {
        var request = new ConfirmEmailRequest(email, token);

        var result = await handler.HandleAsync(request);

        return result switch
        {
            string => Ok(),
            EmailOrConfirmationTokenIsNotValidError error => BadRequest(error),
            List<ValidationFailure> f => f.ToValidationProblem()
        };
    }

    private static async Task<Results<
        Ok<CurrentUserProfileResponse>,
        NotFound<CurrentUserNotFoundError>>> GetCurrentUser(
        [FromServices] IHandler<GetCurrentUserRequest, GetCurrentUserResult> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetCurrentUserRequest(), cancellationToken);

        return result switch
        {
            CurrentUserProfileResponse profile => Ok(profile),
            CurrentUserNotFoundError error => NotFound(error)
        };
    }

    private static async Task<Results<Created, Conflict<UserAlreadyExistsError>, ValidationProblem>> Register(
        [FromServices] IHandler<RegisterRequest, RegisterResponse> handler,
        [FromBody] RegisterRequest request)
    {
        var result = await handler.HandleAsync(request);

        return result switch
        {
            string => Created(),
            List<ValidationFailure> v => v.ToValidationProblem(),
            UserAlreadyExistsError error => Conflict(error)
        };
    }

    private static async Task<Results<
        Ok<LoginTokenResponse>,
        BadRequest<InvalidPasswordError>,
        NotFound<UserNotFoundError>,
        IResult,
        ValidationProblem>> Login(
        [FromServices] IHandler<LoginRequest, LoginResponse> handler,
        [FromBody] LoginRequest request)
    {
        var result = await handler.HandleAsync(request);

        return result switch
        {
            LoginTokenResponse r => Ok(r),
            EmailNotConfirmedError e => Json(e, statusCode: StatusCodes.Status403Forbidden),
            InvalidPasswordError e => BadRequest(e),
            UserNotFoundError e => NotFound(e),
            List<ValidationFailure> f => f.ToValidationProblem()
        };
    }

    private static async Task<Results<Ok<RefreshTokenResponse>, UnauthorizedHttpResult, ValidationProblem>> Refresh(
        [FromServices] IHandler<RefreshRequest, RefreshResponse> handler,
        [FromBody] RefreshRequest request)
    {
        var result = await handler.HandleAsync(request);

        return result switch
        {
            RefreshTokenResponse r => Ok(r),
            InvalidRefreshTokenError e => Unauthorized(),
            List<ValidationFailure> f => f.ToValidationProblem()
        };
    }

    private static async Task<Results<Ok<LogoutSuccessResponse>, UnauthorizedHttpResult, ValidationProblem>> Logout(
        [FromServices] IHandler<LogoutRequest, LogoutResponse> handler,
        [FromBody] LogoutRequest request)
    {
        var result = await handler.HandleAsync(request);

        return result switch
        {
            LogoutSuccessResponse r => Ok(r),
            InvalidRefreshTokenError => Unauthorized(),
            List<ValidationFailure> f => f.ToValidationProblem()
        };
    }

    public static IEndpointRouteBuilder MapIdentityModuleEndpoints(this IEndpointRouteBuilder app)
    {
        var identityGroup = app.MapGroup("/identity").WithTags("Identity");

        identityGroup.MapGet("/me", GetCurrentUser)
            .RequireAuthorization()
            .WithName("GetCurrentUser")
            .WithSummary("Gets the authenticated user's profile.")
            .WithDescription("Returns the first name, last name, and email of the authenticated user.")
            .Produces<CurrentUserProfileResponse>(StatusCodes.Status200OK)
            .Produces<CurrentUserNotFoundError>(StatusCodes.Status404NotFound);

        identityGroup.MapPost("/register", Register)
            .WithName("RegisterUser")
            .WithSummary("Registers a new user.")
            .WithDescription("Creates a new user account with the provided details.");

        identityGroup.MapPost("/login", Login)
            .WithName("LoginUser")
            .WithSummary("Logs in a user.")
            .WithDescription("Authenticates a user and returns JWT and refresh tokens.");

        identityGroup.MapPost("/refresh", Refresh)
            .WithName("RefreshToken")
            .WithSummary("Refreshes authentication tokens.")
            .WithDescription("Uses a refresh token to obtain a new access token and refresh token.");

        identityGroup.MapPost("/logout", Logout)
            .WithName("LogoutUser")
            .WithSummary("Logs out a user.")
            .WithDescription("Revokes the current refresh token.");

        identityGroup.MapGet("confirm-email", ConfirmEmail)
            .WithName("ConfirmEmail")
            .WithSummary("Confirms email address.")
            .WithDescription("Confirms email address.");

        return app;
    }
}