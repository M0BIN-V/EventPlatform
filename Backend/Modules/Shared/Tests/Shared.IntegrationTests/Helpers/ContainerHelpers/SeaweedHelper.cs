using System.Data.Common;
using System.Text.Json;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace Shared.IntegrationTests.Helpers.ContainerHelpers;

public static class SeaweedHelper
{
    private const string SeaweedAccessKey = "integration-test";
    private const string SeaweedSecretKey = "integration-test-secret";
    private const int SeaweedS3Port = 8333;
    private const int SeaweedMasterPort = 9333;
    private const string SeaweedConfigPath = "/etc/seaweedfs/s3.json";

    public static IContainer Build()
    {
        var config = new
        {
            identities = new[]
            {
                new
                {
                    name = "integration-tests",
                    credentials = new[] { new { accessKey = SeaweedAccessKey, secretKey = SeaweedSecretKey } },
                    actions = new[] { "Admin", "Read", "Write", "List", "Tagging" }
                }
            }
        };

        return new ContainerBuilder("chrislusf/seaweedfs:latest")
            .WithPortBinding(SeaweedS3Port, true)
            .WithPortBinding(SeaweedMasterPort, true)
            .WithResourceMapping(JsonSerializer.SerializeToUtf8Bytes(config), SeaweedConfigPath)
            .WithCommand(
                "server",
                "-s3",
                $"-s3.port={SeaweedS3Port}",
                $"-s3.config={SeaweedConfigPath}",
                "-dir=/data")
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(request =>
                request.ForPort(SeaweedMasterPort).ForPath("/cluster/status")))
            .Build();
    }

    public static string GetConnectionString(IContainer seaweedContainer)
    {
        var connectionString = new DbConnectionStringBuilder
        {
            ["Endpoint"] = $"http://{seaweedContainer.Hostname}:{seaweedContainer.GetMappedPublicPort(SeaweedS3Port)}",
            ["AccessKey"] = SeaweedAccessKey,
            ["SecretKey"] = SeaweedSecretKey
        };

        return connectionString.ConnectionString;
    }
}