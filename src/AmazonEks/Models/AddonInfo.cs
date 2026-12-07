using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record AddonInfo
{
    /// <summary>
    /// The name of the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonName")]
    public string? AddonName { get; init; }

    /// <summary>
    /// The type of the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// An object representing information about available add-on versions and compatible Kubernetes versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonVersions")]
    public IReadOnlyList<AddonVersionInfo>? AddonVersions { get; init; }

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
    /// The default Kubernetes namespace where this addon is typically installed if no custom namespace is specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultNamespace")]
    public string? DefaultNamespace { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddonInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddonName.ValueEquals(other.AddonName)
            && Type.ValueEquals(other.Type)
            && AddonVersions.ValueEquals(other.AddonVersions)
            && Publisher.ValueEquals(other.Publisher)
            && Owner.ValueEquals(other.Owner)
            && MarketplaceInformation.ValueEquals(other.MarketplaceInformation)
            && DefaultNamespace.ValueEquals(other.DefaultNamespace)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddonName);
        hash.AddValue(Type);
        hash.AddValue(AddonVersions);
        hash.AddValue(Publisher);
        hash.AddValue(Owner);
        hash.AddValue(MarketplaceInformation);
        hash.AddValue(DefaultNamespace);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
