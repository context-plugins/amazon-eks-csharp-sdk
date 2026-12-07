using AmazonEks.Models;

namespace AmazonEks.Requests.NodeGroups;

/// <summary>
/// The inputs of the CreateNodegroup operation.
/// </summary>
public sealed record CreateNodegroupRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    public ClustersNodeGroupsRequest? Body { get; init; }
}
