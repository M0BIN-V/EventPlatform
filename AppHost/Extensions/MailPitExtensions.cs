using Aspire.Hosting.Dotnet;

namespace AppHost.Extensions;

public static class MailPitExtensions
{
    public static IResourceBuilder<DotnetProjectResource> ConfigureMailSettings(
        this IResourceBuilder<DotnetProjectResource> api,
        IResourceBuilder<MailPitContainerResource> mailpit)
    {
        return api.WithEnvironment(context =>
        {
            var smtp = mailpit.GetEndpoint("smtp");

            context.EnvironmentVariables["Notification__EmailSettings__SmtpServer"] = smtp.Host;
            context.EnvironmentVariables["Notification__EmailSettings__Port"] = smtp.Property(EndpointProperty.Port);
            context.EnvironmentVariables["Notification__EmailSettings__Username"] = "";
            context.EnvironmentVariables["Notification__EmailSettings__Password"] = "";
            context.EnvironmentVariables["Notification__EmailSettings__EnableSsl"] = "false";
            context.EnvironmentVariables["Notification__EmailSettings__DefaultFromEmail"] = "noreply@eventplatform.local";
            context.EnvironmentVariables["Notification__EmailSettings__DefaultFromName"] = "Event Platform";
            context.EnvironmentVariables["Notification__EmailSettings__Security"] = "Auto";
        });
    }
}