using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using WebApp.Models.Identity;

namespace WebApp.Services;

public sealed class IdentityApi(HttpClient httpClient)
{
    public async Task<CurrentUserProfileResponse> GetCurrentUserAsync(
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "api/identity/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<CurrentUserProfileResponse>(cancellationToken)
                ?? throw new InvalidOperationException("The current-user endpoint returned an empty response.");
        }

        throw await CreateApiExceptionAsync(response, cancellationToken);
    }

    public async Task<LoginTokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("api/identity/login", request, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<LoginTokenResponse>(cancellationToken)
                ?? throw new InvalidOperationException("The login endpoint returned an empty response.");
        }

        throw await CreateApiExceptionAsync(response, cancellationToken);
    }

    public async Task RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("api/identity/register", request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw await CreateApiExceptionAsync(response, cancellationToken);
        }
    }

    public async Task ConfirmEmailAsync(string email, string token, CancellationToken cancellationToken = default)
    {
        var query = $"api/identity/confirm-email?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
        using var response = await httpClient.GetAsync(query, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw await CreateApiExceptionAsync(response, cancellationToken);
        }
    }

    public async Task LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("api/identity/logout", request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw await CreateApiExceptionAsync(response, cancellationToken);
        }
    }

    private static async Task<IdentityApiException> CreateApiExceptionAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        ApiErrorPayload? error;
        try
        {
            error = await response.Content.ReadFromJsonAsync<ApiErrorPayload>(cancellationToken);
        }
        catch (JsonException)
        {
            error = null;
        }

        var message = error?.Message
            ?? error?.Detail
            ?? error?.Errors?.Values.FirstOrDefault()?.FirstOrDefault();

        return new IdentityApiException(response.StatusCode, message);
    }

    private sealed class ApiErrorPayload
    {
        public string? Message { get; init; }
        public string? Detail { get; init; }
        public Dictionary<string, string[]>? Errors { get; init; }
    }
}

public sealed class IdentityApiException(HttpStatusCode statusCode, string? message)
    : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
