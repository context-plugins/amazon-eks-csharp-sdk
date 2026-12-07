using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record HorizontalPodAutoscalerControllerConfigResponse
{
    /// <summary>
    /// The interval between each sync of the horizontal pod autoscaler.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("horizontalPodAutoscalerSyncPeriod")]
    public string? HorizontalPodAutoscalerSyncPeriod { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
