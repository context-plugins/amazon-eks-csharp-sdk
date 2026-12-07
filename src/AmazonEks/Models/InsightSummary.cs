using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record InsightSummary
{
    /// <summary>
    /// The ID of the insight.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the insight.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The category of the insight.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public Category? Category { get; init; }

    /// <summary>
    /// The Kubernetes minor version associated with an insight if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kubernetesVersion")]
    public string? KubernetesVersion { get; init; }

    /// <summary>
    /// The time Amazon EKS last successfully completed a refresh of this insight check on the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRefreshTime")]
    public DateTimeOffset? LastRefreshTime { get; init; }

    /// <summary>
    /// The time the status of the insight last changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastTransitionTime")]
    public DateTimeOffset? LastTransitionTime { get; init; }

    /// <summary>
    /// The description of the insight which includes alert criteria, remediation recommendation, and additional resources (contains Markdown).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("insightStatus")]
    public InsightStatus? InsightStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
