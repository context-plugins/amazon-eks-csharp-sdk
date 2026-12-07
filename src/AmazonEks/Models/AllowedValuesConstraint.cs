using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record AllowedValuesConstraint
{
    /// <summary>
    /// The list of allowed values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedValues")]
    public IReadOnlyList<string>? AllowedValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AllowedValuesConstraint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedValues.ValueEquals(other.AllowedValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
