using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record DescribeAddonConfigurationResponse
{
    /// <summary>
    /// The name of the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonName")]
    public string? AddonName { get; init; }

    /// <summary>
    /// The version of the add-on. The version must match one of the versions returned by DescribeAddonVersions .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonVersion")]
    public string? AddonVersion { get; init; }

    /// <summary>
    /// A JSON schema that's used to validate the configuration values you provide when an add-on is created or updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationSchema")]
    public string? ConfigurationSchema { get; init; }

    /// <summary>
    /// The Kubernetes service account name used by the add-on, and any suggested IAM policies. Use this information to create an IAM Role for the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podIdentityConfiguration")]
    public IReadOnlyList<AddonPodIdentityConfiguration>? PodIdentityConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAddonConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddonName.ValueEquals(other.AddonName)
            && AddonVersion.ValueEquals(other.AddonVersion)
            && ConfigurationSchema.ValueEquals(other.ConfigurationSchema)
            && PodIdentityConfiguration.ValueEquals(other.PodIdentityConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddonName);
        hash.AddValue(AddonVersion);
        hash.AddValue(ConfigurationSchema);
        hash.AddValue(PodIdentityConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
