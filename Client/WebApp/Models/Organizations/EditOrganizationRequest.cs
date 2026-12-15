namespace WebApp.Models.Organizations;

public sealed record EditOrganizationRequest(string NewName, string NewSlug, string NewDescription);
