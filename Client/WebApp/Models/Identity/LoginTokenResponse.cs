namespace WebApp.Models.Identity;

public sealed record LoginTokenResponse(string AccessToken, string RefreshToken);
