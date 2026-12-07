using System.Text.Json.Serialization;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record CancellationAmazonElasticKubernetesServiceIdentityProviderConfigsApi
{
    /// <summary>
    /// The current status of the cancellation. Valid values are InProgress, Failed, and Successful.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusCancellation? Status { get; init; }

    /// <summary>
    /// A message providing additional details about the cancellation, such as the reason for the cancellation or failure details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
