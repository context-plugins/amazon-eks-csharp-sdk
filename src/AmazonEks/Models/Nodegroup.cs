using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record Nodegroup
{
    /// <summary>
    /// The name associated with an Amazon EKS managed node group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodegroupName")]
    public string? NodegroupName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the managed node group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodegroupArn")]
    public string? NodegroupArn { get; init; }

    /// <summary>
    /// The name of your cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterName")]
    public string? ClusterName { get; init; }

    /// <summary>
    /// The Kubernetes version of the managed node group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    /// <summary>
    /// If the node group was deployed using a launch template with a custom AMI, then this is the AMI ID that was specified in the launch template. For node groups that weren't deployed using a launch template, this is the version of the Amazon EKS optimized AMI that the node group was deployed with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("releaseVersion")]
    public string? ReleaseVersion { get; init; }

    /// <summary>
    /// The Unix epoch timestamp at object creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The Unix epoch timestamp for the last modification to the object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modifiedAt")]
    public DateTimeOffset? ModifiedAt { get; init; }

    /// <summary>
    /// The current status of the managed node group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAmazonElasticKubernetesServiceNodeGroupsApi? Status { get; init; }

    /// <summary>
    /// The capacity type of your managed node group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityType")]
    public CapacityType? CapacityType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scalingConfig")]
    public NodegroupScalingConfig? ScalingConfig { get; init; }

    /// <summary>
    /// If the node group wasn't deployed with a launch template, then this is the instance type that is associated with the node group. If the node group was deployed with a launch template, then this is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceTypes")]
    public IReadOnlyList<string>? InstanceTypes { get; init; }

    /// <summary>
    /// The subnets that were specified for the Auto Scaling group that is associated with your node group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnets")]
    public IReadOnlyList<string>? Subnets { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remoteAccess")]
    public RemoteAccessConfig? RemoteAccess { get; init; }

    /// <summary>
    /// If the node group was deployed using a launch template with a custom AMI, then this is CUSTOM. For node groups that weren't deployed using a launch template, this is the AMI type that was specified in the node group configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amiType")]
    public AmiType? AmiType { get; init; }

    /// <summary>
    /// The IAM role associated with your node group. The Amazon EKS node kubelet daemon makes calls to Amazon Web Services APIs on your behalf. Nodes receive permissions for these API calls through an IAM instance profile and associated policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeRole")]
    public string? NodeRole { get; init; }

    /// <summary>
    /// The Kubernetes labels applied to the nodes in the node group. Only labels that are applied with the Amazon EKS API are shown here. There may be other Kubernetes labels applied to the nodes in this group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labels")]
    public IReadOnlyDictionary<string, string>? Labels
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Kubernetes taints to be applied to the nodes in the node group when they are created. Effect is one of No_Schedule, Prefer_No_Schedule, or No_Execute. Kubernetes taints can be used together with tolerations to control how workloads are scheduled to your nodes. For more information, see Node taints on managed node groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taints")]
    public IReadOnlyList<Taint>? Taints { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resources")]
    public NodegroupResources? Resources { get; init; }

    /// <summary>
    /// If the node group wasn't deployed with a launch template, then this is the disk size in the node group configuration. If the node group was deployed with a launch template, then this is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("diskSize")]
    public int? DiskSize { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("health")]
    public NodegroupHealth? Health { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateConfig")]
    public NodegroupUpdateConfig? UpdateConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeRepairConfig")]
    public NodeRepairConfig? NodeRepairConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchTemplate")]
    public LaunchTemplateSpecification? LaunchTemplate { get; init; }

    /// <summary>
    /// Metadata that assists with categorization and organization. Each tag consists of a key and an optional value. You define both. Tags don't propagate to any other cluster or Amazon Web Services resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("warmPoolConfig")]
    public WarmPoolConfig? WarmPoolConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Nodegroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NodegroupName.ValueEquals(other.NodegroupName)
            && NodegroupArn.ValueEquals(other.NodegroupArn)
            && ClusterName.ValueEquals(other.ClusterName)
            && Version.ValueEquals(other.Version)
            && ReleaseVersion.ValueEquals(other.ReleaseVersion)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ModifiedAt.ValueEquals(other.ModifiedAt)
            && Status.ValueEquals(other.Status)
            && CapacityType.ValueEquals(other.CapacityType)
            && ScalingConfig.ValueEquals(other.ScalingConfig)
            && InstanceTypes.ValueEquals(other.InstanceTypes)
            && Subnets.ValueEquals(other.Subnets)
            && RemoteAccess.ValueEquals(other.RemoteAccess)
            && AmiType.ValueEquals(other.AmiType)
            && NodeRole.ValueEquals(other.NodeRole)
            && Labels.ValueEquals(other.Labels)
            && Taints.ValueEquals(other.Taints)
            && Resources.ValueEquals(other.Resources)
            && DiskSize.ValueEquals(other.DiskSize)
            && Health.ValueEquals(other.Health)
            && UpdateConfig.ValueEquals(other.UpdateConfig)
            && NodeRepairConfig.ValueEquals(other.NodeRepairConfig)
            && LaunchTemplate.ValueEquals(other.LaunchTemplate)
            && Tags.ValueEquals(other.Tags)
            && WarmPoolConfig.ValueEquals(other.WarmPoolConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NodegroupName);
        hash.AddValue(NodegroupArn);
        hash.AddValue(ClusterName);
        hash.AddValue(Version);
        hash.AddValue(ReleaseVersion);
        hash.AddValue(CreatedAt);
        hash.AddValue(ModifiedAt);
        hash.AddValue(Status);
        hash.AddValue(CapacityType);
        hash.AddValue(ScalingConfig);
        hash.AddValue(InstanceTypes);
        hash.AddValue(Subnets);
        hash.AddValue(RemoteAccess);
        hash.AddValue(AmiType);
        hash.AddValue(NodeRole);
        hash.AddValue(Labels);
        hash.AddValue(Taints);
        hash.AddValue(Resources);
        hash.AddValue(DiskSize);
        hash.AddValue(Health);
        hash.AddValue(UpdateConfig);
        hash.AddValue(NodeRepairConfig);
        hash.AddValue(LaunchTemplate);
        hash.AddValue(Tags);
        hash.AddValue(WarmPoolConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
