using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record NodeRepairConfig
{
    /// <summary>
    /// Specifies whether to enable node auto repair for the node group. Node auto repair is disabled by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// Specify a count threshold of unhealthy nodes, above which node auto repair actions will stop. When using this, you cannot also set maxUnhealthyNodeThresholdPercentage at the same time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxUnhealthyNodeThresholdCount")]
    public int? MaxUnhealthyNodeThresholdCount { get; init; }

    /// <summary>
    /// Specify a percentage threshold of unhealthy nodes, above which node auto repair actions will stop. When using this, you cannot also set maxUnhealthyNodeThresholdCount at the same time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxUnhealthyNodeThresholdPercentage")]
    public int? MaxUnhealthyNodeThresholdPercentage { get; init; }

    /// <summary>
    /// Specify the maximum number of nodes that can be repaired concurrently or in parallel, expressed as a count of unhealthy nodes. This gives you finer-grained control over the pace of node replacements. When using this, you cannot also set maxParallelNodesRepairedPercentage at the same time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxParallelNodesRepairedCount")]
    public int? MaxParallelNodesRepairedCount { get; init; }

    /// <summary>
    /// Specify the maximum number of nodes that can be repaired concurrently or in parallel, expressed as a percentage of unhealthy nodes. This gives you finer-grained control over the pace of node replacements. When using this, you cannot also set maxParallelNodesRepairedCount at the same time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxParallelNodesRepairedPercentage")]
    public int? MaxParallelNodesRepairedPercentage { get; init; }

    /// <summary>
    /// Specify granular overrides for specific repair actions. These overrides control the repair action and the repair delay time before a node is considered eligible for repair. If you use this, you must specify all the values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeRepairConfigOverrides")]
    public IReadOnlyList<NodeRepairConfigOverrides>? NodeRepairConfigOverrides { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NodeRepairConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Enabled.ValueEquals(other.Enabled)
            && MaxUnhealthyNodeThresholdCount.ValueEquals(other.MaxUnhealthyNodeThresholdCount)
            && MaxUnhealthyNodeThresholdPercentage.ValueEquals(other.MaxUnhealthyNodeThresholdPercentage)
            && MaxParallelNodesRepairedCount.ValueEquals(other.MaxParallelNodesRepairedCount)
            && MaxParallelNodesRepairedPercentage.ValueEquals(other.MaxParallelNodesRepairedPercentage)
            && NodeRepairConfigOverrides.ValueEquals(other.NodeRepairConfigOverrides)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Enabled);
        hash.AddValue(MaxUnhealthyNodeThresholdCount);
        hash.AddValue(MaxUnhealthyNodeThresholdPercentage);
        hash.AddValue(MaxParallelNodesRepairedCount);
        hash.AddValue(MaxParallelNodesRepairedPercentage);
        hash.AddValue(NodeRepairConfigOverrides);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
