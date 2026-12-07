using AmazonEks.Models;

namespace AmazonEks.Requests.EksAnywhereSubscriptions;

/// <summary>
/// The inputs of the CreateEksAnywhereSubscription operation.
/// </summary>
public sealed record CreateEksAnywhereSubscriptionRequest
{
    public EksAnywhereSubscriptionsRequest? Body { get; init; }
}
