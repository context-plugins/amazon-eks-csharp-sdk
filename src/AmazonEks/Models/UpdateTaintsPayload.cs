using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record UpdateTaintsPayload
{
    /// <summary>
    /// Kubernetes taints to be added or updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addOrUpdateTaints")]
    public IReadOnlyList<Taint>? AddOrUpdateTaints { get; init; }

    /// <summary>
    /// Kubernetes taints to remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("removeTaints")]
    public IReadOnlyList<Taint>? RemoveTaints { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateTaintsPayload? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddOrUpdateTaints.ValueEquals(other.AddOrUpdateTaints)
            && RemoveTaints.ValueEquals(other.RemoveTaints)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddOrUpdateTaints);
        hash.AddValue(RemoveTaints);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
