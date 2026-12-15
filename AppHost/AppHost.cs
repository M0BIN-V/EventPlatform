using AppHost.Extensions;
using AppHost.SeaweedFs;
using JasperFx.Aspire;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder
    .AddPostgres("event-platform-postgres")
    .WithImage("postgis/postgis", "17-3.7")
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
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume()
    .WithSeaweedAdmin(a => a
        .WithLifetime(ContainerLifetime.Persistent)
        .WithDataVolume()
        .WithPassword(s3AdminPass).WithUserName(s3AdminUser)
        .WithDataVolume().WithPassword(s3AdminPass).WithUserName(s3AdminUser));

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
    .AddEFMigrations(
        "identity-module-migrations",
        "Identity.Infrastructure.Persistence.DbContext.EfIdentityDbContext")
    .WithMigrationsProject(
        "../Backend/Modules/Identity/Src/Identity.Infrastructure/Identity.Infrastructure.csproj")
    .RunDatabaseUpdateOnStart()
    .WithReference(database)
    .WaitFor(database);


var organizationMigration = api
    .AddEFMigrations(
        "organization-module-migrations",
        "Organizations.Infrastructure.Persistence.DbContext.EfOrganizationDbContext")
    .WithMigrationsProject(
        "../Backend/Modules/Organizations/Src/Organizations.Infrastructure/Organizations.Infrastructure.csproj")
    .RunDatabaseUpdateOnStart()
    .WithReference(database)
    .WaitFor(database);


api.WaitForCompletion(identityMigration)
    .WaitForCompletion(organizationMigration);

api.WaitForCompletion(identityMigration)
    .WaitForCompletion(organizationMigration);

builder.AddDotnetProject("event-platform-webapp", "../Client/WebApp/WebApp.csproj")
    .WithReference(api)
    .WithEnvironment("Api__BaseUrl", "https+http://event-platform-api")
    .WaitFor(api);


builder.Build().Run();