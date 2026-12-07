using Aspire.Hosting.ApplicationModel;

namespace AppHost.SeaweedFs;

/// <summary>
///     A SeaweedFS container running in "server" mode (master + volume + filer + S3 gateway).
/// </summary>
public sealed class SeaweedFsResource : ContainerResource, IResourceWithConnectionString
{
    internal const string S3EndpointName = "s3";
    internal const string MasterEndpointName = "master";

    internal const int S3TargetPort = 8333;
    internal const int MasterTargetPort = 9333;

    // Verify with `curl -i http://localhost:<s3-port>/status` on the image tag you pin.
    internal const string S3HealthPath = "/status";
    internal const string MasterHealthPath = "/cluster/status";

    internal const string GeneratedConfigDirectory = "/etc/seaweedfs";
    internal const string GeneratedConfigFileName = "s3.json";
    internal const string CustomConfigPath = "/etc/seaweedfs-custom/s3.json";

    private readonly List<SeaweedFsBucketResource> _buckets = [];
    private EndpointReference? _masterReference;
    private EndpointReference? _s3Reference;

    public SeaweedFsResource(
        [ResourceName] string name,
        ParameterResource accessKey,
        ParameterResource secretKey) : base(name)
    {
        AccessKeyParameter = accessKey ?? throw new ArgumentNullException(nameof(accessKey));
        SecretKeyParameter = secretKey ?? throw new ArgumentNullException(nameof(secretKey));
    }

    /// <summary>S3 access key parameter.</summary>
    public ParameterResource AccessKeyParameter { get; internal set; }

    /// <summary>S3 secret key parameter.</summary>
    public ParameterResource SecretKeyParameter { get; internal set; }

    /// <summary>Buckets declared with <c>AddBucket</c>; created automatically once the server is ready.</summary>
    public IReadOnlyList<SeaweedFsBucketResource> Buckets => _buckets;

    public EndpointReference S3Endpoint => _s3Reference ??= new EndpointReference(this, S3EndpointName);

    public EndpointReference MasterEndpoint => _masterReference ??= new EndpointReference(this, MasterEndpointName);

    /// <summary>Format: <c>Endpoint=http://host:port;AccessKey=...;SecretKey=...</c></summary>
    public ReferenceExpression ConnectionStringExpression =>
        ReferenceExpression.Create(
            $"Endpoint={S3Endpoint.Property(EndpointProperty.Url)};AccessKey={AccessKeyParameter};SecretKey={SecretKeyParameter}");

    /// <summary>Host path of a user-supplied s3.json, if <c>WithS3ConfigFile</c> was used.</summary>
    internal string? CustomS3ConfigHostPath { get; set; }

    /// <summary>Per-volume size limit (MB). Small by default so dev machines don't run out of volume slots.</summary>
    internal int VolumeSizeLimitMb { get; set; } = 1024;

    internal List<string> AllowedOrigins { get; } = [];

    internal void AddBucketResource(SeaweedFsBucketResource bucket) => _buckets.Add(bucket);

    public IEnumerable<KeyValuePair<string, ReferenceExpression>> GetConnectionProperties()
    {
        yield return new("Host", ReferenceExpression.Create($"{S3Endpoint.Property(EndpointProperty.Host)}"));
        yield return new("Port", ReferenceExpression.Create($"{S3Endpoint.Property(EndpointProperty.Port)}"));
        yield return new("S3Url", ReferenceExpression.Create($"{S3Endpoint.Property(EndpointProperty.Url)}"));
        yield return new("MasterUrl", ReferenceExpression.Create($"{MasterEndpoint.Property(EndpointProperty.Url)}"));
        yield return new("AccessKey", ReferenceExpression.Create($"{AccessKeyParameter}"));
        yield return new("SecretKey", ReferenceExpression.Create($"{SecretKeyParameter}"));
    }
}