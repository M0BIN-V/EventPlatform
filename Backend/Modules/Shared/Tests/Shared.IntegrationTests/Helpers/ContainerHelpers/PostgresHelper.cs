using Testcontainers.PostgreSql;

namespace Shared.IntegrationTests.Helpers.ContainerHelpers;

public static class PostgresHelper
{
    public static PostgreSqlContainer Build(string image = "postgres:18.3")
    {
        return new PostgreSqlBuilder(image)
            .WithDatabase("event-platform-db")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();
    }
}