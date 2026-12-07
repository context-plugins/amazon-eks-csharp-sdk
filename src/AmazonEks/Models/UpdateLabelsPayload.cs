using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record UpdateLabelsPayload
{
    /// <summary>
    /// The Kubernetes labels to add or update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addOrUpdateLabels")]
    public IReadOnlyDictionary<string, string>? AddOrUpdateLabels
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Kubernetes labels to remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("removeLabels")]
    public IReadOnlyList<string>? RemoveLabels { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateLabelsPayload? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddOrUpdateLabels.ValueEquals(other.AddOrUpdateLabels)
            && RemoveLabels.ValueEquals(other.RemoveLabels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddOrUpdateLabels);
        hash.AddValue(RemoveLabels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
