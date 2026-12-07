using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record OutpostConfigResponse
{
    /// <summary>
    /// The ARN of the Outpost that you specified for use with your local Amazon EKS cluster on Outposts.
    /// </summary>
    [JsonPropertyName("outpostArns")]
    public required IReadOnlyList<string> OutpostArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon EC2 instance type for the Kubernetes control plane instances of your local Amazon EKS cluster on Amazon Web Services Outposts. The instance type is the same for all control plane instances.
    /// </summary>
    [JsonPropertyName("controlPlaneInstanceType")]
    public required string ControlPlaneInstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlPlanePlacement")]
    public ControlPlanePlacementResponse? ControlPlanePlacement { get; init; }

    /// <summary>
    /// The Amazon EC2 instance type for etcd instances of your local Amazon EKS cluster on Amazon Web Services Outposts. The instance type is the same for all etcd instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("etcdInstanceType")]
    public string? EtcdInstanceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("etcdPlacement")]
    public EtcdPlacementResponse? EtcdPlacement { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OutpostConfigResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OutpostArns.ValueEquals(other.OutpostArns)
            && ControlPlaneInstanceType.ValueEquals(other.ControlPlaneInstanceType)
            && ControlPlanePlacement.ValueEquals(other.ControlPlanePlacement)
            && EtcdInstanceType.ValueEquals(other.EtcdInstanceType)
            && EtcdPlacement.ValueEquals(other.EtcdPlacement)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OutpostArns);
        hash.AddValue(ControlPlaneInstanceType);
        hash.AddValue(ControlPlanePlacement);
        hash.AddValue(EtcdInstanceType);
        hash.AddValue(EtcdPlacement);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
