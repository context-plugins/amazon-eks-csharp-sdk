using AmazonEks.Models;

namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the RegisterCluster operation.
/// </summary>
public sealed record RegisterClusterRequest
{
    public ClusterRegistrationsRequest? Body { get; init; }
}
