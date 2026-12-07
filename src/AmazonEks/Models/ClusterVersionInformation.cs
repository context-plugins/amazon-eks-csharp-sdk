using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record ClusterVersionInformation
{
    /// <summary>
    /// The Kubernetes version for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterVersion")]
    public string? ClusterVersion { get; init; }

    /// <summary>
    /// The type of cluster this version is for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterType")]
    public string? ClusterType { get; init; }

    /// <summary>
    /// Default platform version for this Kubernetes version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultPlatformVersion")]
    public string? DefaultPlatformVersion { get; init; }

    /// <summary>
    /// Indicates if this is a default version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultVersion")]
    public bool? DefaultVersion { get; init; }

    /// <summary>
    /// The release date of this cluster version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("releaseDate")]
    public DateTimeOffset? ReleaseDate { get; init; }

    /// <summary>
    /// Date when standard support ends for this version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endOfStandardSupportDate")]
    public DateTimeOffset? EndOfStandardSupportDate { get; init; }

    /// <summary>
    /// Date when extended support ends for this version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endOfExtendedSupportDate")]
    public DateTimeOffset? EndOfExtendedSupportDate { get; init; }

    /// <summary>
    /// This field is deprecated. Use versionStatus instead, as that field matches for input and output of this action. Current status of this cluster version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusClusterVersionInformation? Status { get; init; }

    /// <summary>
    /// Current status of this cluster version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("versionStatus")]
    public VersionStatus? VersionStatus { get; init; }

    /// <summary>
    /// The patch version of Kubernetes for this cluster version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kubernetesPatchVersion")]
    public string? KubernetesPatchVersion { get; init; }

    /// <summary>
    /// The available provisioned control plane scaling tiers and their capabilities for this Kubernetes version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlPlaneScalingTiers")]
    public IReadOnlyList<ControlPlaneScalingTierInfo>? ControlPlaneScalingTiers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlPlaneComponentConfig")]
    public ControlPlaneConfigInfo? ControlPlaneComponentConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClusterVersionInformation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterVersion.ValueEquals(other.ClusterVersion)
            && ClusterType.ValueEquals(other.ClusterType)
            && DefaultPlatformVersion.ValueEquals(other.DefaultPlatformVersion)
            && DefaultVersion.ValueEquals(other.DefaultVersion)
            && ReleaseDate.ValueEquals(other.ReleaseDate)
            && EndOfStandardSupportDate.ValueEquals(other.EndOfStandardSupportDate)
            && EndOfExtendedSupportDate.ValueEquals(other.EndOfExtendedSupportDate)
            && Status.ValueEquals(other.Status)
            && VersionStatus.ValueEquals(other.VersionStatus)
            && KubernetesPatchVersion.ValueEquals(other.KubernetesPatchVersion)
            && ControlPlaneScalingTiers.ValueEquals(other.ControlPlaneScalingTiers)
            && ControlPlaneComponentConfig.ValueEquals(other.ControlPlaneComponentConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterVersion);
        hash.AddValue(ClusterType);
        hash.AddValue(DefaultPlatformVersion);
        hash.AddValue(DefaultVersion);
        hash.AddValue(ReleaseDate);
        hash.AddValue(EndOfStandardSupportDate);
        hash.AddValue(EndOfExtendedSupportDate);
        hash.AddValue(Status);
        hash.AddValue(VersionStatus);
        hash.AddValue(KubernetesPatchVersion);
        hash.AddValue(ControlPlaneScalingTiers);
        hash.AddValue(ControlPlaneComponentConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
