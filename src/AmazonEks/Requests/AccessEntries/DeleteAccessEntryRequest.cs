namespace AmazonEks.Requests.AccessEntries;

/// <summary>
/// The inputs of the DeleteAccessEntry operation.
/// </summary>
public sealed record DeleteAccessEntryRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The ARN of the IAM principal for the AccessEntry.
    /// </summary>
    public required string PrincipalArn { get; init; }
}
