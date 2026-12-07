using AmazonEks.Models;

namespace AmazonEks.Requests.Clusters;

/// <summary>
/// The inputs of the CreateCluster operation.
/// </summary>
public sealed record CreateClusterRequest
{
    public ClustersRequest? Body { get; init; }
}
