using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record OutpostConfigRequest
{
    /// <summary>
    /// The ARN of the Outpost that you want to use for your local Amazon EKS cluster on Outposts. Only a single Outpost ARN is supported.
    /// </summary>
    [JsonPropertyName("outpostArns")]
    public required IReadOnlyList<string> OutpostArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon EC2 instance type for the Kubernetes control plane instances of your local Amazon EKS cluster on Amazon Web Services Outposts. This instance type applies to all control plane instances and cannot be changed after cluster creation. For more information, see Capacity considerations in the Amazon EKS User Guide.
    /// </summary>
    [JsonPropertyName("controlPlaneInstanceType")]
    public required string ControlPlaneInstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlPlanePlacement")]
    public ControlPlanePlacementRequest? ControlPlanePlacement { get; init; }

    /// <summary>
    /// The Amazon EC2 instance type for etcd instances of your local Amazon EKS cluster on Amazon Web Services Outposts. This instance type applies to all etcd instances and cannot be changed after cluster creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("etcdInstanceType")]
    public string? EtcdInstanceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("etcdPlacement")]
    public EtcdPlacementRequest? EtcdPlacement { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OutpostConfigRequest? other)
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
