namespace AmazonEks.Requests.EksAnywhereSubscriptions;

/// <summary>
/// The inputs of the DescribeEksAnywhereSubscription operation.
/// </summary>
public sealed record DescribeEksAnywhereSubscriptionRequest
{
    /// <summary>
    /// The ID of the subscription.
    /// </summary>
    public required string Id { get; init; }
}
