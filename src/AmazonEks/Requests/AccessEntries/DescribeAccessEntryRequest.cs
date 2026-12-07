namespace AmazonEks.Requests.AccessEntries;

/// <summary>
/// The inputs of the DescribeAccessEntry operation.
/// </summary>
public sealed record DescribeAccessEntryRequest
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
