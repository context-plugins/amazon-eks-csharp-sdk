using AmazonEks.Models;

namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the ListInsights operation.
/// </summary>
public sealed record ListInsightsRequest
{
    /// <summary>
    /// The name of the Amazon EKS cluster associated with the insights.
    /// </summary>
    public required string ClusterName { get; init; }

    public ClustersInsightsRequest? Body { get; init; }
}
