using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record Insight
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

    /// <summary>
    /// A summary of how to remediate the finding of this insight if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendation")]
    public string? Recommendation { get; init; }

    /// <summary>
    /// Links to sources that provide additional context on the insight.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalInfo")]
    public IReadOnlyDictionary<string, string>? AdditionalInfo
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The details about each resource listed in the insight check result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resources")]
    public IReadOnlyList<InsightResourceDetail>? Resources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("categorySpecificSummary")]
    public InsightCategorySpecificSummary? CategorySpecificSummary { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Insight? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Category.ValueEquals(other.Category)
            && KubernetesVersion.ValueEquals(other.KubernetesVersion)
            && LastRefreshTime.ValueEquals(other.LastRefreshTime)
            && LastTransitionTime.ValueEquals(other.LastTransitionTime)
            && Description.ValueEquals(other.Description)
            && InsightStatus.ValueEquals(other.InsightStatus)
            && Recommendation.ValueEquals(other.Recommendation)
            && AdditionalInfo.ValueEquals(other.AdditionalInfo)
            && Resources.ValueEquals(other.Resources)
            && CategorySpecificSummary.ValueEquals(other.CategorySpecificSummary)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Category);
        hash.AddValue(KubernetesVersion);
        hash.AddValue(LastRefreshTime);
        hash.AddValue(LastTransitionTime);
        hash.AddValue(Description);
        hash.AddValue(InsightStatus);
        hash.AddValue(Recommendation);
        hash.AddValue(AdditionalInfo);
        hash.AddValue(Resources);
        hash.AddValue(CategorySpecificSummary);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
