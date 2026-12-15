using WebApp.Components;
using WebApp.Services;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args).AddServiceDefaults();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient<IdentityApi>((services, client) =>
{
    var apiBaseUrl = services.GetRequiredService<IConfiguration>()["Api:BaseUrl"];
    if (!Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var baseAddress))
    {
        throw new InvalidOperationException("Configure Api:BaseUrl with the Web API base URL.");
    }

    client.BaseAddress = baseAddress;
});
builder.Services.AddHttpClient<OrganizationApi>((services, client) =>
{
    var apiBaseUrl = services.GetRequiredService<IConfiguration>()["Api:BaseUrl"];
    if (!Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var baseAddress))
    {
        throw new InvalidOperationException("Configure Api:BaseUrl with the Web API base URL.");
    }

    client.BaseAddress = baseAddress;
});
builder.Services.AddScoped<IdentitySession>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapDefaultEndpoints();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();