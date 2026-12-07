using AmazonEks.Models;

namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the UpdateClusterConfig operation.
/// </summary>
public sealed record UpdateClusterConfigRequest
{
    /// <summary>
    /// The name of the Amazon EKS cluster to update.
    /// </summary>
    public required string Name { get; init; }

    public ClustersUpdateConfigRequest? Body { get; init; }
}
