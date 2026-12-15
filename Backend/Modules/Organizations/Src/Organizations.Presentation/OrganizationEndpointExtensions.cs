using System.Security.Claims;
using BuildingBlocks.Application;
using Files.Contracts.Features.CreateUpload;
using FluentValidation.Results;
using Organizations.Application.Features.ChangeProfilePicture;
using Organizations.Application.Features.CreateOrganization;
using Organizations.Application.Features.EditOrganization;
using Organizations.Application.Features.GetMyOrganizations;
using ApplicationEditOrganizationRequest = Organizations.Application.Features.EditOrganization.EditOrganizationRequest;

namespace Organizations.Presentation;

public static class OrganizationEndpointExtensions
{
    private static async Task<Results<
            Created<CreateOrganizationResponseData>,
            ValidationProblem,
            Conflict<OrganizationSlugAlreadyExistsError>>>
        CreateOrganization(
            [FromServices] IHandler<CreateOrganizationRequest, CreateOrganizationResponse> handler,
            [FromBody] CreateOrganizationRequest requestBody,
            ClaimsPrincipal user)
    {
        var request = new CreateOrganizationRequest(requestBody.Name, requestBody.Slug, requestBody.Description);

        var result = await handler.HandleAsync(request);


        return result switch
        {
            CreateOrganizationResponseData d => Created($"/api/organizations/{d.Id}", d),
            OrganizationSlugAlreadyExistsError e => Conflict(e),
            List<ValidationFailure> f => f.ToValidationProblem()
        };
    }

    private static async Task<Results<
            Ok<ViewEditedOrganization>,
            ValidationProblem,
            NotFound<OrganizationNotFoundError>,
            ForbidHttpResult,
            Conflict<OrganizationSlugAlreadyExistsError>>>
        EditOrganization(
            [FromServices] IHandler<ApplicationEditOrganizationRequest, EditOrganizationResponse> handler,
            [FromRoute] string slug,
            [FromBody] EditOrganizationRequest requestBody,
            ClaimsPrincipal user)
    {
        var request =
            new ApplicationEditOrganizationRequest(slug, requestBody.NewName, requestBody.NewSlug,
                requestBody.NewDescription);

        var result = await handler.HandleAsync(request);

        return result switch
        {
            ViewEditedOrganization d => Ok(d),
            OrganizationNotFoundError e => NotFound(e),
            OrganizationUnauthorizedError e => Forbid(),
            OrganizationSlugAlreadyExistsError e => Conflict(e),
            List<ValidationFailure> f => f.ToValidationProblem()
        };
    }

    private static async Task<Results<
            Ok<SuccessCreateUploadResponse>,
            ValidationProblem,
            NotFound<OrganizationNotFoundError>,
            ForbidHttpResult>>
        ChangeProfilePicture(
            [FromServices] IHandler<ChangeProfilePictureRequest, ChangeProfilePictureResponse> handler,
            [FromRoute] string slug,
            [FromBody] ChangeProfilePictureRequestBody requestBody)
    {
        var request = new ChangeProfilePictureRequest(slug, requestBody.ContentType, requestBody.Size);

        var result = await handler.HandleAsync(request);

        return result switch
        {
            SuccessCreateUploadResponse d => Ok(d),
            OrganizationNotFoundError e => NotFound(e),
            OrganizationUnauthorizedError => Forbid(),
            List<ValidationFailure> f => f.ToValidationProblem()
        };
    }

    private static async Task<Ok<GetMyOrganizationsResponse>> GetMyOrganizations(
        [FromServices] IHandler<GetMyOrganizationsRequest, GetMyOrganizationsResponse> handler,
        CancellationToken ct)
    {
        var response = await handler.HandleAsync(new GetMyOrganizationsRequest(), ct);
        return Ok(response);
    }

    public static IEndpointRouteBuilder MapOrganizationModuleEndpoints(this IEndpointRouteBuilder app)
    {
        var orgGroup = app.MapGroup("/organizations")
            .WithTags("Organizations")
            .RequireAuthorization();

        orgGroup.MapGet("/mine", GetMyOrganizations)
            .RequireAuthorization()
            .WithName("GetMyOrganizations")
            .WithSummary("Gets the organizations created by the current user.")
            .WithDescription("Returns the organizations created by the authenticated user.");

        orgGroup.MapPost("", CreateOrganization)
            .WithName("CreateOrganization")
            .WithSummary("Creates a new organization.")
            .WithDescription("Creates a new organization and adds the current user as the owner.")
            .RequireAuthorization();

        orgGroup.MapPut("{slug}", EditOrganization)
            .WithName("EditOrganization")
            .WithSummary("Edits an existing organization.")
            .WithDescription("Edits an existing organization. Only the organization owner can edit it.")
            .RequireAuthorization();

        orgGroup.MapPost("{slug}/profile-picture", ChangeProfilePicture)
            .WithName("ChangeOrganizationProfilePicture")
            .WithSummary("Creates an organization profile picture upload session.")
            .WithDescription("Creates a presigned upload session for the organization profile picture.")
            .RequireAuthorization();

        return app;
    }

    public record EditOrganizationRequest(string NewName, string NewSlug, string NewDescription);

    public record ChangeProfilePictureRequestBody(string ContentType, long Size);
}