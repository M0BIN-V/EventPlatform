using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Notification.Infrastructure.Options;

namespace Shared.IntegrationTests;

public class WebApiFactory(string databaseConnectionString, EmailOptions emailOptions, string s3ConnectionString)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Environment.SetEnvironmentVariable("ConnectionStrings:event-platform-db", databaseConnectionString);
        Environment.SetEnvironmentVariable("ConnectionStrings:event-platform-s3", s3ConnectionString);
        Environment.SetEnvironmentVariable("Auth__EmailConfirmationOptions__WebAppBaseUrl","http://this-is-my-webapp");
        builder.ConfigureServices(s => s.AddSingleton(Options.Create(emailOptions)));
    }
}