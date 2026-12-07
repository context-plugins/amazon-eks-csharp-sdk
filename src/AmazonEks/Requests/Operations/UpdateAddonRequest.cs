using AmazonEks.Models;

namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the UpdateAddon operation.
/// </summary>
public sealed record UpdateAddonRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The name of the add-on. The name must match one of the names returned by ListAddons .
    /// </summary>
    public required string AddonName { get; init; }

    public ClustersAddonsUpdateRequest? Body { get; init; }
}
