using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record FargateProfile
{
    /// <summary>
    /// The name of the Fargate profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fargateProfileName")]
    public string? FargateProfileName { get; init; }

    /// <summary>
    /// The full Amazon Resource Name (ARN) of the Fargate profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fargateProfileArn")]
    public string? FargateProfileArn { get; init; }

    /// <summary>
    /// The name of your cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterName")]
    public string? ClusterName { get; init; }

    /// <summary>
    /// The Unix epoch timestamp at object creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Pod execution role to use for any Pod that matches the selectors in the Fargate profile. For more information, see Pod execution role in the Amazon EKS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podExecutionRoleArn")]
    public string? PodExecutionRoleArn { get; init; }

    /// <summary>
    /// The IDs of subnets to launch a Pod into.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnets")]
    public IReadOnlyList<string>? Subnets { get; init; }

    /// <summary>
    /// The selectors to match for a Pod to use this Fargate profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selectors")]
    public IReadOnlyList<FargateProfileSelector>? Selectors { get; init; }

    /// <summary>
    /// The current status of the Fargate profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAmazonElasticKubernetesServiceFargateProfilesApi? Status { get; init; }

    /// <summary>
    /// Metadata that assists with categorization and organization. Each tag consists of a key and an optional value. You define both. Tags don't propagate to any other cluster or Amazon Web Services resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("health")]
    public FargateProfileHealth? Health { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FargateProfile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FargateProfileName.ValueEquals(other.FargateProfileName)
            && FargateProfileArn.ValueEquals(other.FargateProfileArn)
            && ClusterName.ValueEquals(other.ClusterName)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && PodExecutionRoleArn.ValueEquals(other.PodExecutionRoleArn)
            && Subnets.ValueEquals(other.Subnets)
            && Selectors.ValueEquals(other.Selectors)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && Health.ValueEquals(other.Health)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FargateProfileName);
        hash.AddValue(FargateProfileArn);
        hash.AddValue(ClusterName);
        hash.AddValue(CreatedAt);
        hash.AddValue(PodExecutionRoleArn);
        hash.AddValue(Subnets);
        hash.AddValue(Selectors);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(Health);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
