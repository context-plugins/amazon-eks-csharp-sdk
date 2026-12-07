using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record ControlPlaneScalingTierInfo
{
    /// <summary>
    /// The name of the scaling tier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tierName")]
    public string? TierName { get; init; }

    /// <summary>
    /// The maximum API request concurrency supported by this tier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiRequestConcurrency")]
    public int? ApiRequestConcurrency { get; init; }

    /// <summary>
    /// The maximum pod scheduling rate per second supported by this tier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podSchedulingRatePerSecond")]
    public int? PodSchedulingRatePerSecond { get; init; }

    /// <summary>
    /// The maximum cluster database size in GB supported by this tier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterDatabaseSizeGb")]
    public int? ClusterDatabaseSizeGb { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlPlaneComponentConfigOverrides")]
    public ControlPlaneConfigInfo? ControlPlaneComponentConfigOverrides { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
