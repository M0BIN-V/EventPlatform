using Aspire.Hosting.ApplicationModel;

namespace AppHost.SeaweedFs;

/// <summary>An S3 bucket on a <see cref="SeaweedFsResource" />.</summary>
public sealed class SeaweedFsBucketResource : Resource, IResourceWithParent<SeaweedFsResource>,
    IResourceWithConnectionString
{
    public SeaweedFsBucketResource([ResourceName] string name, string bucketName, SeaweedFsResource parent) : base(name)
    {
        ArgumentException.ThrowIfNullOrEmpty(bucketName);
        BucketName = bucketName;
        Parent = parent ?? throw new ArgumentNullException(nameof(parent));
    }

    public SeaweedFsResource Parent { get; }

    /// <summary>The actual bucket name in S3 (may differ from the Aspire resource name).</summary>
    public string BucketName { get; }

    public ReferenceExpression ConnectionStringExpression =>
        ReferenceExpression.Create($"{Parent.ConnectionStringExpression};Bucket={BucketName}");

    public IEnumerable<KeyValuePair<string, ReferenceExpression>> GetConnectionProperties()
    {
        foreach (var property in Parent.GetConnectionProperties())
        {
            yield return property;
        }

        yield return new("BucketName", ReferenceExpression.Create($"{BucketName}"));
    }
}