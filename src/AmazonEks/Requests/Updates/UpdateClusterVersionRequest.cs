using AmazonEks.Models;

namespace AmazonEks.Requests.Updates;

/// <summary>
/// The inputs of the UpdateClusterVersion operation.
/// </summary>
public sealed record UpdateClusterVersionRequest
{
    /// <summary>
    /// The name of the Amazon EKS cluster to update.
    /// </summary>
    public required string Name { get; init; }

    public ClustersUpdatesRequest? Body { get; init; }
}
