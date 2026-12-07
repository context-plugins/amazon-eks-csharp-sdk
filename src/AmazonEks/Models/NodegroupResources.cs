using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record NodegroupResources
{
    /// <summary>
    /// The Auto Scaling groups associated with the node group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingGroups")]
    public IReadOnlyList<AutoScalingGroup>? AutoScalingGroups { get; init; }

    /// <summary>
    /// The remote access security group associated with the node group. This security group controls SSH access to the nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remoteAccessSecurityGroup")]
    public string? RemoteAccessSecurityGroup { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NodegroupResources? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AutoScalingGroups.ValueEquals(other.AutoScalingGroups)
            && RemoteAccessSecurityGroup.ValueEquals(other.RemoteAccessSecurityGroup)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AutoScalingGroups);
        hash.AddValue(RemoteAccessSecurityGroup);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
