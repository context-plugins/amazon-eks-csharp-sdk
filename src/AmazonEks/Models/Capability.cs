using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record Capability
{
    /// <summary>
    /// The unique name of the capability within the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capabilityName")]
    public string? CapabilityName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the capability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The name of the Amazon EKS cluster that contains this capability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterName")]
    public string? ClusterName { get; init; }

    /// <summary>
    /// The type of capability. Valid values are ACK, ARGOCD, or KRO.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeAck? Type { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that the capability uses to interact with Amazon Web Services services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The current status of the capability. Valid values include: CREATING – The capability is being created. ACTIVE – The capability is running and available. UPDATING – The capability is being updated. DELETING – The capability is being deleted. CREATE_FAILED – The capability creation failed. UPDATE_FAILED – The capability update failed. DELETE_FAILED – The capability deletion failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusCapability? Status { get; init; }

    /// <summary>
    /// The version of the capability software that is currently running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configuration")]
    public CapabilityConfigurationResponse? Configuration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("health")]
    public CapabilityHealth? Health { get; init; }

    /// <summary>
    /// The Unix epoch timestamp in seconds for when the capability was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The Unix epoch timestamp in seconds for when the capability was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modifiedAt")]
    public DateTimeOffset? ModifiedAt { get; init; }

    /// <summary>
    /// The delete propagation policy for the capability. Currently, the only supported value is RETAIN, which keeps all resources managed by the capability when the capability is deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deletePropagationPolicy")]
    public DeletePropagationPolicy? DeletePropagationPolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Capability? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapabilityName.ValueEquals(other.CapabilityName)
            && Arn.ValueEquals(other.Arn)
            && ClusterName.ValueEquals(other.ClusterName)
            && Type.ValueEquals(other.Type)
            && RoleArn.ValueEquals(other.RoleArn)
            && Status.ValueEquals(other.Status)
            && Version.ValueEquals(other.Version)
            && Configuration.ValueEquals(other.Configuration)
            && Tags.ValueEquals(other.Tags)
            && Health.ValueEquals(other.Health)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ModifiedAt.ValueEquals(other.ModifiedAt)
            && DeletePropagationPolicy.ValueEquals(other.DeletePropagationPolicy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapabilityName);
        hash.AddValue(Arn);
        hash.AddValue(ClusterName);
        hash.AddValue(Type);
        hash.AddValue(RoleArn);
        hash.AddValue(Status);
        hash.AddValue(Version);
        hash.AddValue(Configuration);
        hash.AddValue(Tags);
        hash.AddValue(Health);
        hash.AddValue(CreatedAt);
        hash.AddValue(ModifiedAt);
        hash.AddValue(DeletePropagationPolicy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
