namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the DescribeInsight operation.
/// </summary>
public sealed record DescribeInsightRequest
{
    /// <summary>
    /// The name of the cluster to describe the insight for.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The identity of the insight to describe.
    /// </summary>
    public required string Id { get; init; }
}
