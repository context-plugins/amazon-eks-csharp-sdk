using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record ClustersNodeGroupsRequest
{
    /// <summary>
    /// The unique name to give your node group.
    /// </summary>
    [JsonPropertyName("nodegroupName")]
    public required string NodegroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scalingConfig")]
    public NodegroupScalingConfig? ScalingConfig { get; init; }

    /// <summary>
    /// The root device disk size (in GiB) for your node group instances. The default disk size is 20 GiB for Linux and Bottlerocket. The default disk size is 50 GiB for Windows. If you specify launchTemplate, then don't specify diskSize, or the node group deployment will fail. For more information about using launch templates with Amazon EKS, see Customizing managed nodes with launch templates in the Amazon EKS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("diskSize")]
    public int? DiskSize { get; init; }

    /// <summary>
    /// The subnets to use for the Auto Scaling group that is created for your node group. If you specify launchTemplate, then don't specify SubnetId in your launch template, or the node group deployment will fail. For more information about using launch templates with Amazon EKS, see Customizing managed nodes with launch templates in the Amazon EKS User Guide.
    /// </summary>
    [JsonPropertyName("subnets")]
    public required IReadOnlyList<string> Subnets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specify the instance types for a node group. If you specify a GPU instance type, make sure to also specify an applicable GPU AMI type with the amiType parameter. If you specify launchTemplate, then you can specify zero or one instance type in your launch template or you can specify 0-20 instance types for instanceTypes. If however, you specify an instance type in your launch template and specify any instanceTypes, the node group deployment will fail. If you don't specify an instance type in a launch template or for instanceTypes, then t3.medium is used, by default. If you specify Spot for capa
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceTypes")]
    public IReadOnlyList<string>? InstanceTypes { get; init; }

    /// <summary>
    /// The AMI type for your node group. If you specify launchTemplate, and your launch template uses a custom AMI, then don't specify amiType, or the node group deployment will fail. If your launch template uses a Windows custom AMI, then add eks:kube-proxy-windows to your Windows nodes rolearn in the aws-auth ConfigMap. For more information about using launch templates with Amazon EKS, see Customizing managed nodes with launch templates in the Amazon EKS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amiType")]
    public AmiTypeClustersNodeGroupsRequest? AmiType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remoteAccess")]
    public RemoteAccessConfig? RemoteAccess { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role to associate with your node group. The Amazon EKS worker node kubelet daemon makes calls to Amazon Web Services APIs on your behalf. Nodes receive permissions for these API calls through an IAM instance profile and associated policies. Before you can launch nodes and register them into a cluster, you must create an IAM role for those nodes to use when they are launched. For more information, see Amazon EKS node IAM role in the Amazon EKS User Guide . If you specify launchTemplate, then don't specify IamInstanceProfile in your launch template, or t
    /// </summary>
    [JsonPropertyName("nodeRole")]
    public required string NodeRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Kubernetes labels to apply to the nodes in the node group when they are created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labels")]
    public IReadOnlyDictionary<string, string>? Labels
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Kubernetes taints to be applied to the nodes in the node group. For more information, see Node taints on managed node groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taints")]
    public IReadOnlyList<Taint>? Taints { get; init; }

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

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchTemplate")]
    public LaunchTemplateSpecification? LaunchTemplate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateConfig")]
    public NodegroupUpdateConfig? UpdateConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeRepairConfig")]
    public NodeRepairConfig? NodeRepairConfig { get; init; }

    /// <summary>
    /// The capacity type for your node group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityType")]
    public CapacityTypeClustersNodeGroupsRequest? CapacityType { get; init; }

    /// <summary>
    /// The Kubernetes version to use for your managed nodes. By default, the Kubernetes version of the cluster is used, and this is the only accepted specified value. If you specify launchTemplate, and your launch template uses a custom AMI, then don't specify version, or the node group deployment will fail. For more information about using launch templates with Amazon EKS, see Customizing managed nodes with launch templates in the Amazon EKS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    /// <summary>
    /// The AMI version of the Amazon EKS optimized AMI to use with your node group. By default, the latest available AMI version for the node group's current Kubernetes version is used. For information about Linux versions, see Amazon EKS optimized Amazon Linux AMI versions in the Amazon EKS User Guide. Amazon EKS managed node groups support the November 2022 and later releases of the Windows AMIs. For information about Windows versions, see Amazon EKS optimized Windows AMI versions in the Amazon EKS User Guide. If you specify launchTemplate, and your launch template uses a custom AMI, then don't spe
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("releaseVersion")]
    public string? ReleaseVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("warmPoolConfig")]
    public WarmPoolConfig? WarmPoolConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClustersNodeGroupsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NodegroupName.ValueEquals(other.NodegroupName)
            && ScalingConfig.ValueEquals(other.ScalingConfig)
            && DiskSize.ValueEquals(other.DiskSize)
            && Subnets.ValueEquals(other.Subnets)
            && InstanceTypes.ValueEquals(other.InstanceTypes)
            && AmiType.ValueEquals(other.AmiType)
            && RemoteAccess.ValueEquals(other.RemoteAccess)
            && NodeRole.ValueEquals(other.NodeRole)
            && Labels.ValueEquals(other.Labels)
            && Taints.ValueEquals(other.Taints)
            && Tags.ValueEquals(other.Tags)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && LaunchTemplate.ValueEquals(other.LaunchTemplate)
            && UpdateConfig.ValueEquals(other.UpdateConfig)
            && NodeRepairConfig.ValueEquals(other.NodeRepairConfig)
            && CapacityType.ValueEquals(other.CapacityType)
            && Version.ValueEquals(other.Version)
            && ReleaseVersion.ValueEquals(other.ReleaseVersion)
            && WarmPoolConfig.ValueEquals(other.WarmPoolConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NodegroupName);
        hash.AddValue(ScalingConfig);
        hash.AddValue(DiskSize);
        hash.AddValue(Subnets);
        hash.AddValue(InstanceTypes);
        hash.AddValue(AmiType);
        hash.AddValue(RemoteAccess);
        hash.AddValue(NodeRole);
        hash.AddValue(Labels);
        hash.AddValue(Taints);
        hash.AddValue(Tags);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(LaunchTemplate);
        hash.AddValue(UpdateConfig);
        hash.AddValue(NodeRepairConfig);
        hash.AddValue(CapacityType);
        hash.AddValue(Version);
        hash.AddValue(ReleaseVersion);
        hash.AddValue(WarmPoolConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
