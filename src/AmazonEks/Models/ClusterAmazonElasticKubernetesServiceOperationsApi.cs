using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record ClusterAmazonElasticKubernetesServiceOperationsApi
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The Unix epoch timestamp at object creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The Kubernetes server version for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    /// <summary>
    /// The endpoint for your Kubernetes API server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endpoint")]
    public string? Endpoint { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that provides permissions for the Kubernetes control plane to make calls to Amazon Web Services API operations on your behalf.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourcesVpcConfig")]
    public VpcConfigResponse? ResourcesVpcConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kubernetesNetworkConfig")]
    public KubernetesNetworkConfigResponse? KubernetesNetworkConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logging")]
    public LoggingModel? Logging { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identity")]
    public Identity? Identity { get; init; }

    /// <summary>
    /// The current status of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusCluster? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateAuthority")]
    public Certificate? CertificateAuthority { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// The platform version of your Amazon EKS cluster. For more information about clusters deployed on the Amazon Web Services Cloud, see Platform versions in the Amazon EKS User Guide . For more information about local clusters deployed on an Outpost, see Amazon EKS local cluster platform versions in the Amazon EKS User Guide .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformVersion")]
    public string? PlatformVersion { get; init; }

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
    [JsonPropertyName("connectorConfig")]
    public ConnectorConfigResponse? ConnectorConfig { get; init; }

    /// <summary>
    /// The ID of your local Amazon EKS cluster on an Amazon Web Services Outpost. This property isn't available for an Amazon EKS cluster on the Amazon Web Services cloud.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("health")]
    public ClusterHealth? Health { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outpostConfig")]
    public OutpostConfigResponse? OutpostConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessConfig")]
    public AccessConfigResponse? AccessConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("upgradePolicy")]
    public UpgradePolicyResponse? UpgradePolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("zonalShiftConfig")]
    public ZonalShiftConfigResponse? ZonalShiftConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remoteNetworkConfig")]
    public RemoteNetworkConfigResponse? RemoteNetworkConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeConfig")]
    public ComputeConfigResponse? ComputeConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageConfig")]
    public StorageConfigResponse? StorageConfig { get; init; }

    /// <summary>
    /// The current deletion protection setting for the cluster. When true, deletion protection is enabled and the cluster cannot be deleted until protection is disabled. When false, the cluster can be deleted normally. This setting only applies to clusters in an active state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deletionProtection")]
    public bool? DeletionProtection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlPlaneScalingConfig")]
    public ControlPlaneScalingConfig? ControlPlaneScalingConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kubeApiServerConfig")]
    public KubeApiServerConfigResponse? KubeApiServerConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kubeSchedulerConfig")]
    public KubeSchedulerConfigResponse? KubeSchedulerConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kubeControllerManagerConfig")]
    public KubeControllerManagerConfigResponse? KubeControllerManagerConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClusterAmazonElasticKubernetesServiceOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Version.ValueEquals(other.Version)
            && Endpoint.ValueEquals(other.Endpoint)
            && RoleArn.ValueEquals(other.RoleArn)
            && ResourcesVpcConfig.ValueEquals(other.ResourcesVpcConfig)
            && KubernetesNetworkConfig.ValueEquals(other.KubernetesNetworkConfig)
            && Logging.ValueEquals(other.Logging)
            && Identity.ValueEquals(other.Identity)
            && Status.ValueEquals(other.Status)
            && CertificateAuthority.ValueEquals(other.CertificateAuthority)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && PlatformVersion.ValueEquals(other.PlatformVersion)
            && Tags.ValueEquals(other.Tags)
            && EncryptionConfig.ValueEquals(other.EncryptionConfig)
            && ConnectorConfig.ValueEquals(other.ConnectorConfig)
            && Id.ValueEquals(other.Id)
            && Health.ValueEquals(other.Health)
            && OutpostConfig.ValueEquals(other.OutpostConfig)
            && AccessConfig.ValueEquals(other.AccessConfig)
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
        hash.AddValue(Arn);
        hash.AddValue(CreatedAt);
        hash.AddValue(Version);
        hash.AddValue(Endpoint);
        hash.AddValue(RoleArn);
        hash.AddValue(ResourcesVpcConfig);
        hash.AddValue(KubernetesNetworkConfig);
        hash.AddValue(Logging);
        hash.AddValue(Identity);
        hash.AddValue(Status);
        hash.AddValue(CertificateAuthority);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(PlatformVersion);
        hash.AddValue(Tags);
        hash.AddValue(EncryptionConfig);
        hash.AddValue(ConnectorConfig);
        hash.AddValue(Id);
        hash.AddValue(Health);
        hash.AddValue(OutpostConfig);
        hash.AddValue(AccessConfig);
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
