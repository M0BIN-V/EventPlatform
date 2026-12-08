using BuildingBlocks.Application;
using BuildingBlocks.Application.Contracts;
using Files.Contracts.Features.CreateUpload;
using NSubstitute.ReturnsExtensions;
using Organizations.Application.Common.Contracts.Persistence;
using Organizations.Application.Features.ChangeProfilePicture;
using Shared.UnitTests.Abstractions;

namespace Organizations.UnitTests.Application.Features;

public class ChangeProfilePictureHandlerTests : HandlerTest<ChangeProfilePictureHandler,
    ChangeProfilePictureRequest, ChangeProfilePictureResponse>
{
    private readonly IOrganizationUnitOfWork _unitOfWork = For<IOrganizationUnitOfWork>();
    private readonly IHandler<CreateUploadSessionRequest, CreateUploadResponse> _fileUploadHandler =
        For<IHandler<CreateUploadSessionRequest, CreateUploadResponse>>();
    private readonly ICurrentUser _currentUser = For<ICurrentUser>();
    private readonly IOrganizationRepository _organizationRepository = For<IOrganizationRepository>();

    public ChangeProfilePictureHandlerTests()
    {
        var validator = For<IValidator<ChangeProfilePictureRequest>>();
        validator.ValidateAsync(Any<ChangeProfilePictureRequest>(), Any<CancellationToken>())
            .Returns(new ValidationResult());

        Handler = new ChangeProfilePictureHandler(
            _unitOfWork,
            _fileUploadHandler,
            _currentUser,
            _organizationRepository,
            validator);

        Validator = validator;
    }

    protected override ChangeProfilePictureHandler Handler { get; }
    protected override IValidator<ChangeProfilePictureRequest> Validator { get; }

    protected override ChangeProfilePictureRequest GetRequest()
    {
        return new ChangeProfilePictureRequest("test-organization", "image/png", 1024);
    }

    [Fact]
    public async Task HandleAsync_WhenOrganizationDoesNotExist_ReturnsNotFoundError()
    {
        // Arrange
        var request = GetRequest();
        _organizationRepository.GetBySlugAsync(request.Slug, Any<CancellationToken>())
            .ReturnsNull();

        // Act
        var result = await Handler.HandleAsync(request);

        // Assert
        result.Value.ShouldBeOfType<OrganizationNotFoundError>();
        await _fileUploadHandler.DidNotReceive()
            .HandleAsync(Any<CreateUploadSessionRequest>(), Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenCurrentUserIsNotOrganizationCreator_ReturnsUnauthorizedError()
    {
        // Arrange
        var request = GetRequest();
        var organization = new Organization("Test", request.Slug, null, "creator-id");
        _organizationRepository.GetBySlugAsync(request.Slug, Any<CancellationToken>())
            .Returns(organization);
        _currentUser.Id.Returns("different-user-id");

        // Act
        var result = await Handler.HandleAsync(request);

        // Assert
        result.Value.ShouldBeOfType<OrganizationUnauthorizedError>();
        await _fileUploadHandler.DidNotReceive()
            .HandleAsync(Any<CreateUploadSessionRequest>(), Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenUploadSessionIsCreated_UpdatesPendingFileAndSavesChanges()
    {
        // Arrange
        var request = GetRequest();
        const string creatorId = "creator-id";
        var organization = new Organization("Test", request.Slug, null, creatorId);
        var fileId = Guid.NewGuid();
        var uploadResponse = new SuccessCreateUploadResponse(
            Guid.NewGuid(),
            fileId,
            "https://upload.example",
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new Dictionary<string, string>());
        var expectedUploadRequest = new CreateUploadSessionRequest(
            "organization",
            organization.Id.ToString(),
            "profile-picture",
            request.ContentType,
            request.Size);

        _organizationRepository.GetBySlugAsync(request.Slug, Any<CancellationToken>())
            .Returns(organization);
        _currentUser.Id.Returns(creatorId);
        _fileUploadHandler.HandleAsync(expectedUploadRequest, Any<CancellationToken>())
            .Returns(uploadResponse);

        // Act
        var result = await Handler.HandleAsync(request);

        // Assert
        result.Value.ShouldBe(uploadResponse);
        organization.PendingFileId.ShouldBe(fileId);
        _organizationRepository.Received(1).Update(organization);
        await _unitOfWork.Received(1).SaveChangesAsync(Any<CancellationToken>());
        await _fileUploadHandler.Received(1)
            .HandleAsync(expectedUploadRequest, Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenUploadHandlerReturnsValidationErrors_ReturnsErrorsWithoutSaving()
    {
        // Arrange
        var request = GetRequest();
        const string creatorId = "creator-id";
        var organization = new Organization("Test", request.Slug, null, creatorId);
        var errors = new List<ValidationFailure> { new("ContentType", "Unsupported content type") };

        _organizationRepository.GetBySlugAsync(request.Slug, Any<CancellationToken>())
            .Returns(organization);
        _currentUser.Id.Returns(creatorId);
        _fileUploadHandler.HandleAsync(Any<CreateUploadSessionRequest>(), Any<CancellationToken>())
            .Returns(errors);

        // Act
        var result = await Handler.HandleAsync(request);

        // Assert
        result.Value.ShouldBe(errors);
        organization.PendingFileId.ShouldBeNull();
        _organizationRepository.DidNotReceive().Update(Any<Organization>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Any<CancellationToken>());
    }
}
