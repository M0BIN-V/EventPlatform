using Aspire.Hosting.ApplicationModel;

namespace AppHost.SeaweedFs;

/// <summary>
///     The SeaweedFS Admin UI (<c>weed admin</c>) container. Deliberately does not implement IResourceWithParent,
///     because Aspire forbids WaitFor on a parent of such a resource.
/// </summary>
public sealed class SeaweedFsAdminResource : ContainerResource
{
    internal const string HttpEndpointName = "http";
    internal const int AdminTargetPort = 23646;
    internal const string DataPath = "/data";

    public SeaweedFsAdminResource(
        [ResourceName] string name,
        SeaweedFsResource parent,
        ParameterResource userName,
        ParameterResource password) : base(name)
    {
        Parent = parent ?? throw new ArgumentNullException(nameof(parent));
        UserNameParameter = userName ?? throw new ArgumentNullException(nameof(userName));
        PasswordParameter = password ?? throw new ArgumentNullException(nameof(password));
    }

    public SeaweedFsResource Parent { get; }

    /// <summary>Admin dashboard user name parameter.</summary>
    public ParameterResource UserNameParameter { get; internal set; }

    /// <summary>Admin dashboard password parameter.</summary>
    public ParameterResource PasswordParameter { get; internal set; }
}