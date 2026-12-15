using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using WebApp.Models.Organizations;

namespace WebApp.Services;

public sealed class OrganizationApi(HttpClient httpClient)
{
    public async Task<GetMyOrganizationsResponse> GetMineAsync(
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        using var message = new HttpRequestMessage(HttpMethod.Get, "api/organizations/mine");
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await httpClient.SendAsync(message, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<GetMyOrganizationsResponse>(
                       JsonOptions,
                       cancellationToken)
                   ?? throw new InvalidOperationException("The get-my-organizations endpoint returned an empty response.");
        }

        throw await CreateApiExceptionAsync(response, cancellationToken);
    }

    public async Task<CreateOrganizationResponseData> CreateAsync(
        string accessToken,
        CreateOrganizationRequest request,
        CancellationToken cancellationToken = default)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, "api/organizations");
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        message.Content = JsonContent.Create(request, options: JsonOptions);

        using var response = await httpClient.SendAsync(message, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<CreateOrganizationResponseData>(
                       JsonOptions,
                       cancellationToken)
                   ?? throw new InvalidOperationException("The create-organization endpoint returned an empty response.");
        }

        throw await CreateApiExceptionAsync(response, cancellationToken);
    }

    public async Task<EditOrganizationResponseData> EditAsync(
        string accessToken,
        string slug,
        EditOrganizationRequest request,
        CancellationToken cancellationToken = default)
    {
        using var message = new HttpRequestMessage(HttpMethod.Put, $"api/organizations/{Uri.EscapeDataString(slug)}");
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        message.Content = JsonContent.Create(request, options: JsonOptions);

        using var response = await httpClient.SendAsync(message, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<EditOrganizationResponseData>(
                       JsonOptions,
                       cancellationToken)
                   ?? throw new InvalidOperationException("The edit-organization endpoint returned an empty response.");
        }

        throw await CreateApiExceptionAsync(response, cancellationToken);
    }

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static async Task<OrganizationApiException> CreateApiExceptionAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        ApiErrorPayload? error;
        try
        {
            error = await response.Content.ReadFromJsonAsync<ApiErrorPayload>(JsonOptions, cancellationToken);
        }
        catch (JsonException)
        {
            error = null;
        }

        var message = error?.Message
            ?? error?.Detail
            ?? error?.Errors?.Values.FirstOrDefault()?.FirstOrDefault();

        return new OrganizationApiException(response.StatusCode, message);
    }

    private sealed class ApiErrorPayload
    {
        public string? Message { get; init; }
        public string? Detail { get; init; }
        public Dictionary<string, string[]>? Errors { get; init; }
    }
}

public sealed class OrganizationApiException(HttpStatusCode statusCode, string? message)
    : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
