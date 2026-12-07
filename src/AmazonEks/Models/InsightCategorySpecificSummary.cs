using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record InsightCategorySpecificSummary
{
    /// <summary>
    /// The summary information about deprecated resource usage for an insight check in the UPGRADE_READINESS category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deprecationDetails")]
    public IReadOnlyList<DeprecationDetail>? DeprecationDetails { get; init; }

    /// <summary>
    /// A list of AddonCompatibilityDetail objects for Amazon EKS add-ons.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonCompatibilityDetails")]
    public IReadOnlyList<AddonCompatibilityDetail>? AddonCompatibilityDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InsightCategorySpecificSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeprecationDetails.ValueEquals(other.DeprecationDetails)
            && AddonCompatibilityDetails.ValueEquals(other.AddonCompatibilityDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeprecationDetails);
        hash.AddValue(AddonCompatibilityDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
