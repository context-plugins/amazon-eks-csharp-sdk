using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record KubeControllerManagerConfigRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podGcControllerConfig")]
    public PodGcControllerConfigRequest? PodGcControllerConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("horizontalPodAutoscalerControllerConfig")]
    public HorizontalPodAutoscalerControllerConfigRequest? HorizontalPodAutoscalerControllerConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
