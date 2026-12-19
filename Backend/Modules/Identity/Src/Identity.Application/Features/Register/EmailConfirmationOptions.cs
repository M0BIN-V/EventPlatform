namespace Identity.Application.Features.Register;

public class EmailConfirmationOptions
{
    public required string ConfirmationPath { get; init; }
    public required string WebAppBaseUrl { get; init; }
    public string ConfirmationUrl => WebAppBaseUrl + ConfirmationPath;
}