using AmazonEks.Models;

namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the UpdateNodegroupConfig operation.
/// </summary>
public sealed record UpdateNodegroupConfigRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The name of the managed node group to update.
    /// </summary>
    public required string NodegroupName { get; init; }

    public ClustersNodeGroupsUpdateConfigRequest? Body { get; init; }
}
