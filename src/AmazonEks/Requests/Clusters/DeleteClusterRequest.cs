namespace AmazonEks.Requests.Clusters;

/// <summary>
/// The inputs of the DeleteCluster operation.
/// </summary>
public sealed record DeleteClusterRequest
{
    /// <summary>
    /// The name of the cluster to delete.
    /// </summary>
    public required string Name { get; init; }
}
