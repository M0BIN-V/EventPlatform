using DiServiceInstaller;
using Files.Presentation;
using Identity.Presentation;
using Notification.Infrastructure;
using Organizations.Presentation;
using WebApi.Extensions;

namespace WebApi.ServiceInstallers;

public class ModulesInstaller : IServiceInstaller
{
    public void Install(IHostApplicationBuilder builder)
    {
        if (ProcessHelper.IsDesignTimeProcess()) return;

        builder
            .AddIdentityModule()
            .AddNotificationModule()
            .AddOrganizationModule()
            .AddFilesModule();
    }
}