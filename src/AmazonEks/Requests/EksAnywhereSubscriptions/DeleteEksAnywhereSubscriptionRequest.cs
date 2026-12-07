namespace AmazonEks.Requests.EksAnywhereSubscriptions;

/// <summary>
/// The inputs of the DeleteEksAnywhereSubscription operation.
/// </summary>
public sealed record DeleteEksAnywhereSubscriptionRequest
{
    /// <summary>
    /// The ID of the subscription.
    /// </summary>
    public required string Id { get; init; }
}
