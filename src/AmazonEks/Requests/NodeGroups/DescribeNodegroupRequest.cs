namespace AmazonEks.Requests.NodeGroups;

/// <summary>
/// The inputs of the DescribeNodegroup operation.
/// </summary>
public sealed record DescribeNodegroupRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The name of the node group to describe.
    /// </summary>
    public required string NodegroupName { get; init; }
}
