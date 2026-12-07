using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record PodGcControllerConfigResponse
{
    /// <summary>
    /// The number of terminated pods that can exist before the garbage collector starts deleting them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terminatedPodGcThreshold")]
    public int? TerminatedPodGcThreshold { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
