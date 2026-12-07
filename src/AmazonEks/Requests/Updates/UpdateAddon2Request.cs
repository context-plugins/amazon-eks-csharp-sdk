using AmazonEks.Models;

namespace AmazonEks.Requests.Updates;

/// <summary>
/// The inputs of the UpdateAddon2 operation.
/// </summary>
public sealed record UpdateAddon2Request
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
