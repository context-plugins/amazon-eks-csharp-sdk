using System.Text.Json.Serialization;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record NodeRepairConfigOverrides
{
    /// <summary>
    /// Specify an unhealthy condition reported by the node monitoring agent that this override would apply to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeMonitoringCondition")]
    public string? NodeMonitoringCondition { get; init; }

    /// <summary>
    /// Specify a reason reported by the node monitoring agent that this override would apply to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeUnhealthyReason")]
    public string? NodeUnhealthyReason { get; init; }

    /// <summary>
    /// Specify the minimum time in minutes to wait before attempting to repair a node with this specific nodeMonitoringCondition and nodeUnhealthyReason.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minRepairWaitTimeMins")]
    public int? MinRepairWaitTimeMins { get; init; }

    /// <summary>
    /// Specify the repair action to take for nodes when all of the specified conditions are met.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repairAction")]
    public RepairAction? RepairAction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
