using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record EksAnywhereSubscriptionsRequestUpdateEksAnywhereSubscription
{
    /// <summary>
    /// A boolean indicating whether or not to automatically renew the subscription.
    /// </summary>
    [JsonPropertyName("autoRenew")]
    public required bool AutoRenew { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
