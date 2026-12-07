using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record KubeApiServerConfigRequest
{
    /// <summary>
    /// The duration that Kubernetes events are retained. Valid values are single-unit durations such as 30m or 1h.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTtl")]
    public string? EventTtl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceNodePortRange")]
    public ServiceNodePortRange? ServiceNodePortRange { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
