using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record DeprecationDetail
{
    /// <summary>
    /// The deprecated version of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usage")]
    public string? Usage { get; init; }

    /// <summary>
    /// The newer version of the resource to migrate to if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replacedWith")]
    public string? ReplacedWith { get; init; }

    /// <summary>
    /// The version of the software where the deprecated resource version will stop being served.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stopServingVersion")]
    public string? StopServingVersion { get; init; }

    /// <summary>
    /// The version of the software where the newer resource version became available to migrate to if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startServingReplacementVersion")]
    public string? StartServingReplacementVersion { get; init; }

    /// <summary>
    /// Details about Kubernetes clients using the deprecated resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientStats")]
    public IReadOnlyList<ClientStat>? ClientStats { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeprecationDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Usage.ValueEquals(other.Usage)
            && ReplacedWith.ValueEquals(other.ReplacedWith)
            && StopServingVersion.ValueEquals(other.StopServingVersion)
            && StartServingReplacementVersion.ValueEquals(other.StartServingReplacementVersion)
            && ClientStats.ValueEquals(other.ClientStats)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Usage);
        hash.AddValue(ReplacedWith);
        hash.AddValue(StopServingVersion);
        hash.AddValue(StartServingReplacementVersion);
        hash.AddValue(ClientStats);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
