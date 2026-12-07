namespace AmazonEks.Requests.Clusters;

/// <summary>
/// The inputs of the DescribeCluster operation.
/// </summary>
public sealed record DescribeClusterRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string Name { get; init; }
}
