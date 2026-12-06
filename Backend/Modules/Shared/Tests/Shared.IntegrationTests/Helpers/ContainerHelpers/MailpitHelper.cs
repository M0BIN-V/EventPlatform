using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace Shared.IntegrationTests.Helpers.ContainerHelpers;

public static class MailpitHelper
{
    public static IContainer Build()
    {
        return new ContainerBuilder("axllent/mailpit:latest")
            .WithPortBinding(1025, true) // SMTP
            .WithPortBinding(8025, true) // Web UI
            .Build();
    }
}