namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the StartInsightsRefresh operation.
/// </summary>
public sealed record StartInsightsRefreshRequest
{
    /// <summary>
    /// The name of the cluster for the refresh insights operation.
    /// </summary>
    public required string ClusterName { get; init; }
}
