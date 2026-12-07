namespace AppHost.SeaweedFs;

internal static class SeaweedFsContainerImageTags
{
    internal const string Registry = "docker.io";
    internal const string Image = "chrislusf/seaweedfs";

    // TODO: pin to a tested release (check with `docker run --rm chrislusf/seaweedfs version`).
    // Consumers can override per-app with .WithImageTag("x.y").
    internal const string Tag = "latest";
}