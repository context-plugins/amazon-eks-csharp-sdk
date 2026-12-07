namespace AmazonEks.Requests.NodeGroups;

/// <summary>
/// The inputs of the DeleteNodegroup operation.
/// </summary>
public sealed record DeleteNodegroupRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The name of the node group to delete.
    /// </summary>
    public required string NodegroupName { get; init; }
}
