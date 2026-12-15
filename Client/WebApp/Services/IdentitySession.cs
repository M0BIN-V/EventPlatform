using WebApp.Models.Identity;

namespace WebApp.Services;

public sealed class IdentitySession
{
    public string? AccessToken { get; private set; }
    public string? RefreshToken { get; private set; }
    public string? Email { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrEmpty(AccessToken);

    public void SetTokens(LoginTokenResponse tokens, string email)
    {
        AccessToken = tokens.AccessToken;
        RefreshToken = tokens.RefreshToken;
        Email = email;
    }

    public void Clear()
    {
        AccessToken = null;
        RefreshToken = null;
        Email = null;
    }
}
