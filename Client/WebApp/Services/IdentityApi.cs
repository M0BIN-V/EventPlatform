using System.Net;
using System.Net.Http.Json;
using WebApp.Models.Identity;

namespace WebApp.Services;

public sealed class IdentityApi(HttpClient httpClient)
{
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

    private static async Task<IdentityApiException> CreateApiExceptionAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var error = await response.Content.ReadFromJsonAsync<ApiErrorPayload>(cancellationToken);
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
