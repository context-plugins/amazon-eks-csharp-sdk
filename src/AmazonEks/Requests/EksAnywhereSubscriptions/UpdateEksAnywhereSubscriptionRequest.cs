using AmazonEks.Models;

namespace AmazonEks.Requests.EksAnywhereSubscriptions;

/// <summary>
/// The inputs of the UpdateEksAnywhereSubscription operation.
/// </summary>
public sealed record UpdateEksAnywhereSubscriptionRequest
{
    /// <summary>
    /// The ID of the subscription.
    /// </summary>
    public required string Id { get; init; }

    public EksAnywhereSubscriptionsRequestUpdateEksAnywhereSubscription? Body { get; init; }
}
