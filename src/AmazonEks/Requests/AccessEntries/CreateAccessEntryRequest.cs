using AmazonEks.Models;

namespace AmazonEks.Requests.AccessEntries;

/// <summary>
/// The inputs of the CreateAccessEntry operation.
/// </summary>
public sealed record CreateAccessEntryRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    public ClustersAccessEntriesRequest? Body { get; init; }
}
