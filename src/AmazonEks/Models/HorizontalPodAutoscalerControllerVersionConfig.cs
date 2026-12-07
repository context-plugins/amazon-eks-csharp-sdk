using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record HorizontalPodAutoscalerControllerVersionConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("horizontalPodAutoscalerSyncPeriod")]
    public DurationParameterConfig? HorizontalPodAutoscalerSyncPeriod { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
