using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record Addon
{
    /// <summary>
    /// The name of the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonName")]
    public string? AddonName { get; init; }

    /// <summary>
    /// The name of your cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterName")]
    public string? ClusterName { get; init; }

    /// <summary>
    /// The status of the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public Status? Status { get; init; }

    /// <summary>
    /// The version of the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonVersion")]
    public string? AddonVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("health")]
    public AddonHealth? Health { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonArn")]
    public string? AddonArn { get; init; }

    /// <summary>
    /// The Unix epoch timestamp at object creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The Unix epoch timestamp for the last modification to the object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modifiedAt")]
    public DateTimeOffset? ModifiedAt { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that's bound to the Kubernetes ServiceAccount object that the add-on uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAccountRoleArn")]
    public string? ServiceAccountRoleArn { get; init; }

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

    /// <summary>
    /// The publisher of the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publisher")]
    public string? Publisher { get; init; }

    /// <summary>
    /// The owner of the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owner")]
    public string? Owner { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("marketplaceInformation")]
    public MarketplaceInformation? MarketplaceInformation { get; init; }

    /// <summary>
    /// The configuration values that you provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationValues")]
    public string? ConfigurationValues { get; init; }

    /// <summary>
    /// An array of EKS Pod Identity associations owned by the add-on. Each association maps a role to a service account in a namespace in the cluster. For more information, see Attach an IAM Role to an Amazon EKS add-on using EKS Pod Identity in the Amazon EKS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podIdentityAssociations")]
    public IReadOnlyList<string>? PodIdentityAssociations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaceConfig")]
    public AddonNamespaceConfigResponse? NamespaceConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Addon? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddonName.ValueEquals(other.AddonName)
            && ClusterName.ValueEquals(other.ClusterName)
            && Status.ValueEquals(other.Status)
            && AddonVersion.ValueEquals(other.AddonVersion)
            && Health.ValueEquals(other.Health)
            && AddonArn.ValueEquals(other.AddonArn)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ModifiedAt.ValueEquals(other.ModifiedAt)
            && ServiceAccountRoleArn.ValueEquals(other.ServiceAccountRoleArn)
            && Tags.ValueEquals(other.Tags)
            && Publisher.ValueEquals(other.Publisher)
            && Owner.ValueEquals(other.Owner)
            && MarketplaceInformation.ValueEquals(other.MarketplaceInformation)
            && ConfigurationValues.ValueEquals(other.ConfigurationValues)
            && PodIdentityAssociations.ValueEquals(other.PodIdentityAssociations)
            && NamespaceConfig.ValueEquals(other.NamespaceConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddonName);
        hash.AddValue(ClusterName);
        hash.AddValue(Status);
        hash.AddValue(AddonVersion);
        hash.AddValue(Health);
        hash.AddValue(AddonArn);
        hash.AddValue(CreatedAt);
        hash.AddValue(ModifiedAt);
        hash.AddValue(ServiceAccountRoleArn);
        hash.AddValue(Tags);
        hash.AddValue(Publisher);
        hash.AddValue(Owner);
        hash.AddValue(MarketplaceInformation);
        hash.AddValue(ConfigurationValues);
        hash.AddValue(PodIdentityAssociations);
        hash.AddValue(NamespaceConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
