using AmazonEks.Models;

namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the UpdateNodegroupVersion operation.
/// </summary>
public sealed record UpdateNodegroupVersionRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The name of the managed node group to update.
    /// </summary>
    public required string NodegroupName { get; init; }

    public ClustersNodeGroupsUpdateVersionRequest? Body { get; init; }
}
