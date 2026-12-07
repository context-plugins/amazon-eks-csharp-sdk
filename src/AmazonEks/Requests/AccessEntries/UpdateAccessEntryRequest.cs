using AmazonEks.Models;

namespace AmazonEks.Requests.AccessEntries;

/// <summary>
/// The inputs of the UpdateAccessEntry operation.
/// </summary>
public sealed record UpdateAccessEntryRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The ARN of the IAM principal for the AccessEntry.
    /// </summary>
    public required string PrincipalArn { get; init; }

    public ClustersAccessEntriesRequestUpdateAccessEntry? Body { get; init; }
}
