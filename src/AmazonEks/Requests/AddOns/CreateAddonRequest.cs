using AmazonEks.Models;

namespace AmazonEks.Requests.AddOns;

/// <summary>
/// The inputs of the CreateAddon operation.
/// </summary>
public sealed record CreateAddonRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    public ClustersAddonsRequest? Body { get; init; }
}
