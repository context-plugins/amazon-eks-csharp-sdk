using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record KubeControllerManagerVersionConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podGcControllerConfig")]
    public PodGcControllerVersionConfig? PodGcControllerConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("horizontalPodAutoscalerControllerConfig")]
    public HorizontalPodAutoscalerControllerVersionConfig? HorizontalPodAutoscalerControllerConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
