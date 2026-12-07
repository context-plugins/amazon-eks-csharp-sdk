using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record Compatibility
{
    /// <summary>
    /// The supported Kubernetes version of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterVersion")]
    public string? ClusterVersion { get; init; }

    /// <summary>
    /// The supported compute platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformVersions")]
    public IReadOnlyList<string>? PlatformVersions { get; init; }

    /// <summary>
    /// The supported default version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultVersion")]
    public bool? DefaultVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Compatibility? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterVersion.ValueEquals(other.ClusterVersion)
            && PlatformVersions.ValueEquals(other.PlatformVersions)
            && DefaultVersion.ValueEquals(other.DefaultVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterVersion);
        hash.AddValue(PlatformVersions);
        hash.AddValue(DefaultVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
