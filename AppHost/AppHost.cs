using AppHost.Extensions;
using AppHost.SeaweedFs;
using JasperFx.Aspire;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder
    .AddPostgres("event-platform-postgres")
    .WithImage("postgis/postgis", "latest")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgAdmin(config => config
        .WithContainerName("event-platform-pgadmin")
        .WithImage("dpage/pgadmin4", "9.9.0"));

var database = postgres.AddDatabase("event-platform-db");

var mailpit = builder.AddMailPit("event-platform-mailpit")
    .WithLifetime(ContainerLifetime.Persistent);


var s3AdminPass = builder.AddParameter("s3-adminPass", "admin");
var s3AdminUser = builder.AddParameter("s3-adminUser", "admin");
var s3 = builder.AddSeaweedFs("event-platform-s3")
    .WithDataVolume()
    .WithSeaweedAdmin(a =>
        a.WithDataVolume().WithPassword(s3AdminPass).WithUserName(s3AdminUser));

var s3Bucket = s3.AddBucket("event-platform-bucket");

var api = builder
    .AddDotnetProject("event-platform-api", "../Backend/WebApi/WebApi.csproj")
    .WithJasperFxCommands(opts => { opts.IncludeMutatingCommands = true; })
    .WithHttpHealthCheck("/health")
    .WithReference(database).WaitFor(database)
    .WithReference(mailpit).WaitFor(mailpit)
    .ConfigureMailSettings(mailpit).WaitFor(s3)
    .WithReference(s3).WaitFor(s3)
    .WaitFor(s3Bucket);

var identityMigration = api
    .AddEFMigrations("identity-module-migrations",
        "Identity.Infrastructure.Persistence.DbContext.EfIdentityDbContext")
    .RunDatabaseUpdateOnStart()
    .WithReference(database).WaitFor(database)
    .WaitFor(mailpit);


var organizationMigration = api
    .AddEFMigrations(
        "organization-module-migrations",
        "Organizations.Infrastructure.Persistence.DbContext.EfOrganizationDbContext")
    .RunDatabaseUpdateOnStart()
    .WithReference(database).WaitFor(database)
    .WaitFor(mailpit);

api.WaitForCompletion(identityMigration)
    .WaitForCompletion(organizationMigration);


builder.Build().Run();