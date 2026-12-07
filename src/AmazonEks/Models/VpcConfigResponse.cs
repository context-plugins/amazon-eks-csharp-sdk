using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record VpcConfigResponse
{
    /// <summary>
    /// The subnets associated with your cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The security groups associated with the cross-account elastic network interfaces that are used to allow communication between your nodes and the Kubernetes control plane.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// The cluster security group that was created by Amazon EKS for the cluster. Managed node groups use this security group for control-plane-to-data-plane communication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterSecurityGroupId")]
    public string? ClusterSecurityGroupId { get; init; }

    /// <summary>
    /// The VPC associated with your cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// Whether the public API server endpoint is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endpointPublicAccess")]
    public bool? EndpointPublicAccess { get; init; }

    /// <summary>
    /// This parameter indicates whether the Amazon EKS private API server endpoint is enabled. If the Amazon EKS private API server endpoint is enabled, Kubernetes API requests that originate from within your cluster's VPC use the private VPC endpoint instead of traversing the internet. If this value is disabled and you have nodes or Fargate pods in the cluster, then ensure that publicAccessCidrs includes the necessary CIDR blocks for communication with the nodes or Fargate pods. For more information, see Cluster API server endpoint in the Amazon EKS User Guide .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endpointPrivateAccess")]
    public bool? EndpointPrivateAccess { get; init; }

    /// <summary>
    /// The CIDR blocks that are allowed access to your cluster's public Kubernetes API server endpoint. Communication to the endpoint from addresses outside of the CIDR blocks that you specify is denied. The default value is 0.0.0.0/0 and additionally ::/0 for dual-stack <c>IPv6</c> clusters. If you've disabled private endpoint access, make sure that you specify the necessary CIDR blocks for every node and Fargate Pod in the cluster. For more information, see Cluster API server endpoint in the Amazon EKS User Guide . Note that the public endpoints are dual-stack for only IPv6 clusters that are made after
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publicAccessCidrs")]
    public IReadOnlyList<string>? PublicAccessCidrs { get; init; }

    /// <summary>
    /// The current control plane egress routing mode for the cluster. If the cluster is set to AWS_MANAGED, Amazon EKS manages the egress path from the control plane. If the cluster is set to CUSTOMER_ROUTED, you manage the egress path from the control plane in your VPC subnets. Learn more about control plane egress routing in the Amazon EKS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlPlaneEgressMode")]
    public ControlPlaneEgressMode? ControlPlaneEgressMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcConfigResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubnetIds.ValueEquals(other.SubnetIds)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && ClusterSecurityGroupId.ValueEquals(other.ClusterSecurityGroupId)
            && VpcId.ValueEquals(other.VpcId)
            && EndpointPublicAccess.ValueEquals(other.EndpointPublicAccess)
            && EndpointPrivateAccess.ValueEquals(other.EndpointPrivateAccess)
            && PublicAccessCidrs.ValueEquals(other.PublicAccessCidrs)
            && ControlPlaneEgressMode.ValueEquals(other.ControlPlaneEgressMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubnetIds);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(ClusterSecurityGroupId);
        hash.AddValue(VpcId);
        hash.AddValue(EndpointPublicAccess);
        hash.AddValue(EndpointPrivateAccess);
        hash.AddValue(PublicAccessCidrs);
        hash.AddValue(ControlPlaneEgressMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
