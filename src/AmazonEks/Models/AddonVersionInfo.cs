using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record AddonVersionInfo
{
    /// <summary>
    /// The version of the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonVersion")]
    public string? AddonVersion { get; init; }

    /// <summary>
    /// The architectures that the version supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("architecture")]
    public IReadOnlyList<string>? Architecture { get; init; }

    /// <summary>
    /// Indicates the compute type of the add-on version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeTypes")]
    public IReadOnlyList<string>? ComputeTypes { get; init; }

    /// <summary>
    /// An object representing the compatibilities of a version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compatibilities")]
    public IReadOnlyList<Compatibility>? Compatibilities { get; init; }

    /// <summary>
    /// Whether the add-on requires configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiresConfiguration")]
    public bool? RequiresConfiguration { get; init; }

    /// <summary>
    /// Indicates if the add-on requires IAM Permissions to operate, such as networking permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiresIamPermissions")]
    public bool? RequiresIamPermissions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddonVersionInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddonVersion.ValueEquals(other.AddonVersion)
            && Architecture.ValueEquals(other.Architecture)
            && ComputeTypes.ValueEquals(other.ComputeTypes)
            && Compatibilities.ValueEquals(other.Compatibilities)
            && RequiresConfiguration.ValueEquals(other.RequiresConfiguration)
            && RequiresIamPermissions.ValueEquals(other.RequiresIamPermissions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddonVersion);
        hash.AddValue(Architecture);
        hash.AddValue(ComputeTypes);
        hash.AddValue(Compatibilities);
        hash.AddValue(RequiresConfiguration);
        hash.AddValue(RequiresIamPermissions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
