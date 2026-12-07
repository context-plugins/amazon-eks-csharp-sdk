namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the DescribeInsightsRefresh operation.
/// </summary>
public sealed record DescribeInsightsRefreshRequest
{
    /// <summary>
    /// The name of the cluster associated with the insights refresh operation.
    /// </summary>
    public required string ClusterName { get; init; }
}
