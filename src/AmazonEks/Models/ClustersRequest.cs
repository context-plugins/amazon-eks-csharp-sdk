using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record ClustersRequest
{
    /// <summary>
    /// The unique name to give to your cluster. The name can contain only alphanumeric characters (case-sensitive), hyphens, and underscores. It must start with an alphanumeric character and can't be longer than 100 characters. The name must be unique within the Amazon Web Services Region and Amazon Web Services account that you're creating the cluster in.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The desired Kubernetes version for your cluster. If you don't specify a value here, the default version available in Amazon EKS is used. The default version might not be the latest version available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that provides permissions for the Kubernetes control plane to make calls to Amazon Web Services API operations on your behalf. For more information, see Amazon EKS Service IAM Role in the Amazon EKS User Guide .
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("resourcesVpcConfig")]
    public required VpcConfigRequest ResourcesVpcConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kubernetesNetworkConfig")]
    public KubernetesNetworkConfigRequest? KubernetesNetworkConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logging")]
    public LoggingModel? Logging { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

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
    /// The encryption configuration for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionConfig")]
    public IReadOnlyList<EncryptionConfig>? EncryptionConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outpostConfig")]
    public OutpostConfigRequest? OutpostConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessConfig")]
    public CreateAccessConfigRequest? AccessConfig { get; init; }

    /// <summary>
    /// If you set this value to False when creating a cluster, the default networking add-ons will not be installed. The default networking add-ons include vpc-cni, coredns, and kube-proxy. Use this option when you plan to install third-party alternative add-ons or self-manage the default networking add-ons.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bootstrapSelfManagedAddons")]
    public bool? BootstrapSelfManagedAddons { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("upgradePolicy")]
    public UpgradePolicyRequest? UpgradePolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("zonalShiftConfig")]
    public ZonalShiftConfigRequest? ZonalShiftConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remoteNetworkConfig")]
    public RemoteNetworkConfigRequest? RemoteNetworkConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeConfig")]
    public ComputeConfigRequest? ComputeConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageConfig")]
    public StorageConfigRequest? StorageConfig { get; init; }

    /// <summary>
    /// Indicates whether to enable deletion protection for the cluster. When enabled, the cluster cannot be deleted unless deletion protection is first disabled. This helps prevent accidental cluster deletion. Default value is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deletionProtection")]
    public bool? DeletionProtection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlPlaneScalingConfig")]
    public ControlPlaneScalingConfig? ControlPlaneScalingConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kubeApiServerConfig")]
    public KubeApiServerConfigRequest? KubeApiServerConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kubeSchedulerConfig")]
    public KubeSchedulerConfigRequest? KubeSchedulerConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kubeControllerManagerConfig")]
    public KubeControllerManagerConfigRequest? KubeControllerManagerConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClustersRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Version.ValueEquals(other.Version)
            && RoleArn.ValueEquals(other.RoleArn)
            && ResourcesVpcConfig.ValueEquals(other.ResourcesVpcConfig)
            && KubernetesNetworkConfig.ValueEquals(other.KubernetesNetworkConfig)
            && Logging.ValueEquals(other.Logging)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && Tags.ValueEquals(other.Tags)
            && EncryptionConfig.ValueEquals(other.EncryptionConfig)
            && OutpostConfig.ValueEquals(other.OutpostConfig)
            && AccessConfig.ValueEquals(other.AccessConfig)
            && BootstrapSelfManagedAddons.ValueEquals(other.BootstrapSelfManagedAddons)
            && UpgradePolicy.ValueEquals(other.UpgradePolicy)
            && ZonalShiftConfig.ValueEquals(other.ZonalShiftConfig)
            && RemoteNetworkConfig.ValueEquals(other.RemoteNetworkConfig)
            && ComputeConfig.ValueEquals(other.ComputeConfig)
            && StorageConfig.ValueEquals(other.StorageConfig)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && ControlPlaneScalingConfig.ValueEquals(other.ControlPlaneScalingConfig)
            && KubeApiServerConfig.ValueEquals(other.KubeApiServerConfig)
            && KubeSchedulerConfig.ValueEquals(other.KubeSchedulerConfig)
            && KubeControllerManagerConfig.ValueEquals(other.KubeControllerManagerConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Version);
        hash.AddValue(RoleArn);
        hash.AddValue(ResourcesVpcConfig);
        hash.AddValue(KubernetesNetworkConfig);
        hash.AddValue(Logging);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(Tags);
        hash.AddValue(EncryptionConfig);
        hash.AddValue(OutpostConfig);
        hash.AddValue(AccessConfig);
        hash.AddValue(BootstrapSelfManagedAddons);
        hash.AddValue(UpgradePolicy);
        hash.AddValue(ZonalShiftConfig);
        hash.AddValue(RemoteNetworkConfig);
        hash.AddValue(ComputeConfig);
        hash.AddValue(StorageConfig);
        hash.AddValue(DeletionProtection);
        hash.AddValue(ControlPlaneScalingConfig);
        hash.AddValue(KubeApiServerConfig);
        hash.AddValue(KubeSchedulerConfig);
        hash.AddValue(KubeControllerManagerConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
