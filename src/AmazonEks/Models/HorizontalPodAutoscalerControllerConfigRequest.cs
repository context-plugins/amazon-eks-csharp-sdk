using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record HorizontalPodAutoscalerControllerConfigRequest
{
    /// <summary>
    /// The interval between each sync of the horizontal pod autoscaler. Valid values are single-unit durations such as 15s or 1m.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("horizontalPodAutoscalerSyncPeriod")]
    public string? HorizontalPodAutoscalerSyncPeriod { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
