using System.Text.Json;
using System.Text.RegularExpressions;
using Amazon.Runtime;
using Amazon.S3;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Utils;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AppHost.SeaweedFs;

public static class SeaweedFsBuilderExtensions
{
    private const string DataPath = "/data";

    /// <summary>
    ///     Adds a SeaweedFS container (master + volume + filer + S3 gateway) to the app model.
    /// </summary>
    /// <param name="builder">The distributed application builder.</param>
    /// <param name="name">Resource name.</param>
    /// <param name="s3Port">Optional fixed host port for the S3 API (container port 8333).</param>
    /// <param name="masterPort">Optional fixed host port for the master API (container port 9333).</param>
    /// <param name="accessKey">Optional access-key parameter. Defaults to the value "admin".</param>
    /// <param name="secretKey">Optional secret-key parameter. Defaults to a generated password.</param>
    public static IResourceBuilder<SeaweedFsResource> AddSeaweedFs(
        this IDistributedApplicationBuilder builder,
        [ResourceName] string name,
        int? s3Port = null,
        int? masterPort = null,
        IResourceBuilder<ParameterResource>? accessKey = null,
        IResourceBuilder<ParameterResource>? secretKey = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(name);

        // Same approach as Postgres: default user is a plain value, default password is generated and persisted.
        var accessKeyParameter = accessKey?.Resource
            ?? new ParameterResource($"{name}-access-key", _ => "admin");

        var secretKeyParameter = secretKey?.Resource
            ?? ParameterResourceBuilderExtensions.CreateDefaultPasswordParameter(
                builder, $"{name}-secret-key", special: false);

        var resource = new SeaweedFsResource(name, accessKeyParameter, secretKeyParameter);

        // Initializes SSE-S3 key storage; without it recent SeaweedFS logs "no signing key found for STS service".
        // Generated once and persisted by Aspire (like the secret key), so it stays stable across restarts
        // and data volumes remain decryptable.
        var kekParameter = ParameterResourceBuilderExtensions.CreateDefaultPasswordParameter(
            builder, $"{name}-sse-kek", special: false);

        // Create declared buckets once the server is healthy (run mode only).
        builder.Eventing.Subscribe<ResourceReadyEvent>(resource,
            (@event, ct) => CreateBucketsAsync(resource, @event, ct));

        return builder.AddResource(resource)
            .WithImage(SeaweedFsContainerImageTags.Image)
            .WithImageRegistry(SeaweedFsContainerImageTags.Registry)
            .WithImageTag(SeaweedFsContainerImageTags.Tag)
            .WithHttpEndpoint(
                targetPort: SeaweedFsResource.S3TargetPort,
                port: s3Port,
                name: SeaweedFsResource.S3EndpointName)
            .WithHttpEndpoint(
                targetPort: SeaweedFsResource.MasterTargetPort,
                port: masterPort,
                name: SeaweedFsResource.MasterEndpointName)
            .WithContainerFiles(
                SeaweedFsResource.GeneratedConfigDirectory,
                (_, ct) => GenerateS3ConfigAsync(resource, ct))
            .WithArgs(context =>
            {
                var configPath = resource.CustomS3ConfigHostPath is null
                    ? $"{SeaweedFsResource.GeneratedConfigDirectory}/{SeaweedFsResource.GeneratedConfigFileName}"
                    : SeaweedFsResource.CustomConfigPath;

                context.Args.Add("server");
                context.Args.Add("-s3");
                context.Args.Add($"-s3.port={SeaweedFsResource.S3TargetPort}");
                context.Args.Add($"-s3.config={configPath}");
                context.Args.Add($"-dir={DataPath}");
                // Auto-size volume slots from free disk; the default (8) is exhausted after a few buckets.
                context.Args.Add("-volume.max=0");
                context.Args.Add($"-master.volumeSizeLimitMB={resource.VolumeSizeLimitMb}");

                if (resource.AllowedOrigins.Count > 0)
                {
                    context.Args.Add($"-s3.allowedOrigins={string.Join(',', resource.AllowedOrigins)}");
                }
            })
            .WithEnvironment("WEED_S3_SSE_KEK_PASSPHRASE", ReferenceExpression.Create($"{kekParameter}"))
            // Master being up is not enough: dependants must wait for the S3 gateway itself.
            .WithHttpHealthCheck(SeaweedFsResource.MasterHealthPath, endpointName: SeaweedFsResource.MasterEndpointName)
            .WithHttpHealthCheck(SeaweedFsResource.S3HealthPath, endpointName: SeaweedFsResource.S3EndpointName);
    }

    /// <summary>
    ///     Adds a bucket. It is created automatically when the server becomes ready, and the returned resource
    ///     can be passed to <c>WithReference</c>/<c>WaitFor</c> (connection string includes <c>Bucket=</c>).
    /// </summary>
    /// <param name="builder">The SeaweedFS resource builder.</param>
    /// <param name="name">Aspire resource name.</param>
    /// <param name="bucketName">Actual bucket name. Defaults to <paramref name="name" />.</param>
    public static IResourceBuilder<SeaweedFsBucketResource> AddBucket(
        this IResourceBuilder<SeaweedFsResource> builder,
        [ResourceName] string name,
        string? bucketName = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(name);

        bucketName ??= name;
        ValidateBucketName(bucketName);

        var bucket = new SeaweedFsBucketResource(name, bucketName, builder.Resource);
        builder.Resource.AddBucketResource(bucket);

        return builder.ApplicationBuilder.AddResource(bucket);
    }

    /// <summary>Persists <c>/data</c> in a named volume.</summary>
    public static IResourceBuilder<SeaweedFsResource> WithDataVolume(
        this IResourceBuilder<SeaweedFsResource> builder,
        string? name = null,
        bool isReadOnly = false)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.WithVolume(name ?? VolumeNameGenerator.Generate(builder, "data"), DataPath, isReadOnly);
    }

    /// <summary>Persists <c>/data</c> in a host directory.</summary>
    public static IResourceBuilder<SeaweedFsResource> WithDataBindMount(
        this IResourceBuilder<SeaweedFsResource> builder,
        string source,
        bool isReadOnly = false)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(source);
        return builder.WithBindMount(source, DataPath, isReadOnly);
    }

    /// <summary>Overrides the S3 access key.</summary>
    public static IResourceBuilder<SeaweedFsResource> WithAccessKey(
        this IResourceBuilder<SeaweedFsResource> builder,
        IResourceBuilder<ParameterResource> accessKey)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(accessKey);
        builder.Resource.AccessKeyParameter = accessKey.Resource;
        return builder;
    }

    /// <summary>Overrides the S3 secret key.</summary>
    public static IResourceBuilder<SeaweedFsResource> WithSecretKey(
        this IResourceBuilder<SeaweedFsResource> builder,
        IResourceBuilder<ParameterResource> secretKey)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(secretKey);
        builder.Resource.SecretKeyParameter = secretKey.Resource;
        return builder;
    }

    /// <summary>Sets the fixed host port of the S3 API (null = random).</summary>
    public static IResourceBuilder<SeaweedFsResource> WithS3HostPort(
        this IResourceBuilder<SeaweedFsResource> builder, int? port)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.WithEndpoint(SeaweedFsResource.S3EndpointName, e => e.Port = port);
    }

    /// <summary>Sets the fixed host port of the master API (null = random).</summary>
    public static IResourceBuilder<SeaweedFsResource> WithMasterHostPort(
        this IResourceBuilder<SeaweedFsResource> builder, int? port)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.WithEndpoint(SeaweedFsResource.MasterEndpointName, e => e.Port = port);
    }

    /// <summary>Overrides the per-volume size limit in MB (default 1024 for dev).</summary>
    public static IResourceBuilder<SeaweedFsResource> WithVolumeSizeLimit(
        this IResourceBuilder<SeaweedFsResource> builder, int megabytes)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(megabytes, 0);
        builder.Resource.VolumeSizeLimitMb = megabytes;
        return builder;
    }

    /// <summary>Restricts browser CORS origins on the S3 gateway (e.g. for presigned uploads from a SPA).</summary>
    public static IResourceBuilder<SeaweedFsResource> WithAllowedOrigins(
        this IResourceBuilder<SeaweedFsResource> builder, params string[] origins)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(origins);
        builder.Resource.AllowedOrigins.AddRange(origins);
        return builder;
    }

    /// <summary>
    ///     Uses your own s3.json (mounted read-only) instead of the generated identity config.
    ///     Set the access/secret key to match an identity defined in that file.
    /// </summary>
    public static IResourceBuilder<SeaweedFsResource> WithS3ConfigFile(
        this IResourceBuilder<SeaweedFsResource> builder,
        string configFilePath)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(configFilePath);

        builder.Resource.CustomS3ConfigHostPath = configFilePath;
        return builder.WithBindMount(configFilePath, SeaweedFsResource.CustomConfigPath, isReadOnly: true);
    }

    /// <summary>
    ///     Adds the SeaweedFS Admin UI container (dev tooling, excluded from the publish manifest),
    ///     connected to this resource's master.
    /// </summary>
    public static IResourceBuilder<SeaweedFsResource> WithSeaweedAdmin(
        this IResourceBuilder<SeaweedFsResource> builder,
        Action<IResourceBuilder<SeaweedFsAdminResource>>? configureContainer = null,
        string? containerName = null,
        IResourceBuilder<ParameterResource>? userName = null,
        IResourceBuilder<ParameterResource>? password = null)
    {
        ArgumentNullException.ThrowIfNull(builder);

        var parent = builder.Resource;

        if (builder.ApplicationBuilder.Resources
                .OfType<SeaweedFsAdminResource>()
                .Any(r => ReferenceEquals(r.Parent, parent)))
        {
            throw new DistributedApplicationException(
                $"The SeaweedFS resource '{parent.Name}' already has an admin UI.");
        }

        // The admin UI binds to loopback unless a password is set, so credentials are always configured.
        // Defaults: user "admin" and a generated password (override with the parameters or WithUserName/WithPassword).
        var adminName = containerName ?? $"{parent.Name}-admin";
        var userNameParameter = userName?.Resource
            ?? new ParameterResource($"{adminName}-username", _ => "admin");
        var passwordParameter = password?.Resource
            ?? ParameterResourceBuilderExtensions.CreateDefaultPasswordParameter(
                builder.ApplicationBuilder, $"{adminName}-password", special: false);

        var admin = new SeaweedFsAdminResource(adminName, parent, userNameParameter, passwordParameter);

        var adminBuilder = builder.ApplicationBuilder.AddResource(admin)
            .WithImage(SeaweedFsContainerImageTags.Image)
            .WithImageRegistry(SeaweedFsContainerImageTags.Registry)
            .WithImageTag(SeaweedFsContainerImageTags.Tag)
            .WithHttpEndpoint(
                targetPort: SeaweedFsAdminResource.AdminTargetPort,
                name: SeaweedFsAdminResource.HttpEndpointName)
            .WithArgs(context =>
            {
                context.Args.Add("admin");
                context.Args.Add($"-port={SeaweedFsAdminResource.AdminTargetPort}");
                context.Args.Add($"-dataDir={SeaweedFsAdminResource.DataPath}");
                context.Args.Add("-ip=0.0.0.0");
                context.Args.Add(ReferenceExpression.Create($"-adminUser={admin.UserNameParameter}"));
                context.Args.Add(ReferenceExpression.Create($"-adminPassword={admin.PasswordParameter}"));
                // Resolves to "<master-container>:9333" on the container network.
                context.Args.Add(ReferenceExpression.Create(
                    $"-master={parent.MasterEndpoint.Property(EndpointProperty.HostAndPort)}"));
            })
            .WithParentRelationship(parent)
            .WaitFor(builder)
            .ExcludeFromManifest();

        configureContainer?.Invoke(adminBuilder);

        return builder;
    }

    /// <summary>Overrides the admin dashboard user name.</summary>
    public static IResourceBuilder<SeaweedFsAdminResource> WithUserName(
        this IResourceBuilder<SeaweedFsAdminResource> builder,
        IResourceBuilder<ParameterResource> userName)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(userName);
        builder.Resource.UserNameParameter = userName.Resource;
        return builder;
    }

    /// <summary>Overrides the admin dashboard password.</summary>
    public static IResourceBuilder<SeaweedFsAdminResource> WithPassword(
        this IResourceBuilder<SeaweedFsAdminResource> builder,
        IResourceBuilder<ParameterResource> password)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(password);
        builder.Resource.PasswordParameter = password.Resource;
        return builder;
    }

    /// <summary>Persists the admin UI state in a named volume.</summary>
    public static IResourceBuilder<SeaweedFsAdminResource> WithDataVolume(
        this IResourceBuilder<SeaweedFsAdminResource> builder,
        string? name = null,
        bool isReadOnly = false)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.WithVolume(name ?? VolumeNameGenerator.Generate(builder, "data"),
            SeaweedFsAdminResource.DataPath, isReadOnly);
    }

    /// <summary>Sets a fixed host port for the admin UI.</summary>
    public static IResourceBuilder<SeaweedFsAdminResource> WithHostPort(
        this IResourceBuilder<SeaweedFsAdminResource> builder, int? port)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.WithEndpoint(SeaweedFsAdminResource.HttpEndpointName, e => e.Port = port);
    }

    private static async Task<IEnumerable<ContainerFileSystemItem>> GenerateS3ConfigAsync(
        SeaweedFsResource resource,
        CancellationToken cancellationToken)
    {
        // A user-supplied file is bind-mounted instead; nothing to generate.
        if (resource.CustomS3ConfigHostPath is not null)
        {
            return [];
        }

        var accessKey = await resource.AccessKeyParameter.GetValueAsync(cancellationToken).ConfigureAwait(false);
        var secretKey = await resource.SecretKeyParameter.GetValueAsync(cancellationToken).ConfigureAwait(false);

        var config = new
        {
            identities = new[]
            {
                new
                {
                    name = "aspire",
                    credentials = new[] { new { accessKey, secretKey } },
                    actions = new[] { "Admin", "Read", "Write", "List", "Tagging" }
                }
            }
        };

        return
        [
            new ContainerFile
            {
                Name = SeaweedFsResource.GeneratedConfigFileName,
                Contents = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true })
            }
        ];
    }

    private static async Task CreateBucketsAsync(
        SeaweedFsResource server,
        ResourceReadyEvent @event,
        CancellationToken cancellationToken)
    {
        if (server.Buckets.Count == 0)
        {
            return;
        }

        var logger = @event.Services.GetRequiredService<ResourceLoggerService>().GetLogger(server);
        var notifications = @event.Services.GetRequiredService<ResourceNotificationService>();

        var accessKey = await server.AccessKeyParameter.GetValueAsync(cancellationToken).ConfigureAwait(false);
        var secretKey = await server.SecretKeyParameter.GetValueAsync(cancellationToken).ConfigureAwait(false);

        using var client = new AmazonS3Client(
            new BasicAWSCredentials(accessKey, secretKey),
            new AmazonS3Config
            {
                ServiceURL = server.S3Endpoint.Url, // host-side URL (AppHost talks to the mapped port)
                ForcePathStyle = true,
                AuthenticationRegion = "us-east-1",
                // Avoid CRC trailer checksums that some S3-compatible servers don't understand.
                RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
                ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
            });

        foreach (var bucket in server.Buckets)
        {
            try
            {
                await notifications.PublishUpdateAsync(bucket,
                    s => s with { State = KnownResourceStates.Starting }).ConfigureAwait(false);

                try
                {
                    await client.PutBucketAsync(bucket.BucketName, cancellationToken).ConfigureAwait(false);
                    logger.LogInformation("Created bucket '{Bucket}'.", bucket.BucketName);
                }
                catch (AmazonS3Exception ex) when (
                    ex.ErrorCode is "BucketAlreadyOwnedByYou" or "BucketAlreadyExists")
                {
                    logger.LogDebug("Bucket '{Bucket}' already exists.", bucket.BucketName);
                }

                await notifications.PublishUpdateAsync(bucket,
                    s => s with { State = KnownResourceStates.Running }).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Failed to create bucket '{Bucket}'.", bucket.BucketName);
                await notifications.PublishUpdateAsync(bucket,
                    s => s with { State = KnownResourceStates.FailedToStart }).ConfigureAwait(false);
            }
        }
    }

    private static void ValidateBucketName(string bucketName)
    {
        // S3 rules (simplified): 3-63 chars, lowercase letters, digits, dots, hyphens; start/end alphanumeric.
        if (bucketName.Length is < 3 or > 63 || !Regex.IsMatch(bucketName, "^[a-z0-9][a-z0-9.-]*[a-z0-9]$"))
        {
            throw new ArgumentException(
                $"'{bucketName}' is not a valid S3 bucket name (3-63 chars, lowercase letters, digits, '.' and '-').",
                nameof(bucketName));
        }
    }
}