using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The keys associated with an update request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeUpdateParam>))]
public sealed class TypeUpdateParam : OpenStringEnum<TypeUpdateParam>
{
    private TypeUpdateParam(string value) : base(value)
    {
    }

    public static readonly TypeUpdateParam Version = new("Version");

    public static readonly TypeUpdateParam PlatformVersion = new("PlatformVersion");

    public static readonly TypeUpdateParam EndpointPrivateAccess = new("EndpointPrivateAccess");

    public static readonly TypeUpdateParam EndpointPublicAccess = new("EndpointPublicAccess");

    public static readonly TypeUpdateParam ClusterLogging = new("ClusterLogging");

    public static readonly TypeUpdateParam DesiredSize = new("DesiredSize");

    public static readonly TypeUpdateParam LabelsToAdd = new("LabelsToAdd");

    public static readonly TypeUpdateParam LabelsToRemove = new("LabelsToRemove");

    public static readonly TypeUpdateParam TaintsToAdd = new("TaintsToAdd");

    public static readonly TypeUpdateParam TaintsToRemove = new("TaintsToRemove");

    public static readonly TypeUpdateParam MaxSize = new("MaxSize");

    public static readonly TypeUpdateParam MinSize = new("MinSize");

    public static readonly TypeUpdateParam ReleaseVersion = new("ReleaseVersion");

    public static readonly TypeUpdateParam PublicAccessCidrs = new("PublicAccessCidrs");

    public static readonly TypeUpdateParam LaunchTemplateName = new("LaunchTemplateName");

    public static readonly TypeUpdateParam LaunchTemplateVersion = new("LaunchTemplateVersion");

    public static readonly TypeUpdateParam IdentityProviderConfig = new("IdentityProviderConfig");

    public static readonly TypeUpdateParam EncryptionConfig = new("EncryptionConfig");

    public static readonly TypeUpdateParam AddonVersion = new("AddonVersion");

    public static readonly TypeUpdateParam ServiceAccountRoleArn = new("ServiceAccountRoleArn");

    public static readonly TypeUpdateParam ResolveConflicts = new("ResolveConflicts");

    public static readonly TypeUpdateParam MaxUnavailable = new("MaxUnavailable");

    public static readonly TypeUpdateParam MaxUnavailablePercentage = new("MaxUnavailablePercentage");

    public static readonly TypeUpdateParam NodeRepairEnabled = new("NodeRepairEnabled");

    public static readonly TypeUpdateParam UpdateStrategy = new("UpdateStrategy");

    public static readonly TypeUpdateParam ConfigurationValues = new("ConfigurationValues");

    public static readonly TypeUpdateParam SecurityGroups = new("SecurityGroups");

    public static readonly TypeUpdateParam Subnets = new("Subnets");

    public static readonly TypeUpdateParam AuthenticationMode = new("AuthenticationMode");

    public static readonly TypeUpdateParam PodIdentityAssociations = new("PodIdentityAssociations");

    public static readonly TypeUpdateParam UpgradePolicy = new("UpgradePolicy");

    public static readonly TypeUpdateParam ZonalShiftConfig = new("ZonalShiftConfig");

    public static readonly TypeUpdateParam ComputeConfig = new("ComputeConfig");

    public static readonly TypeUpdateParam StorageConfig = new("StorageConfig");

    public static readonly TypeUpdateParam KubernetesNetworkConfig = new("KubernetesNetworkConfig");

    public static readonly TypeUpdateParam RemoteNetworkConfig = new("RemoteNetworkConfig");

    public static readonly TypeUpdateParam DeletionProtection = new("DeletionProtection");

    public static readonly TypeUpdateParam NodeRepairConfig = new("NodeRepairConfig");

    public static readonly TypeUpdateParam RoleArn = new("RoleArn");

    public static readonly TypeUpdateParam RoleMappingsToAddOrUpdate = new("RoleMappingsToAddOrUpdate");

    public static readonly TypeUpdateParam RoleMappingsToRemove = new("RoleMappingsToRemove");

    public static readonly TypeUpdateParam NetworkAccess = new("NetworkAccess");

    public static readonly TypeUpdateParam VendedLogs = new("VendedLogs");

    public static readonly TypeUpdateParam UpdatedTier = new("UpdatedTier");

    public static readonly TypeUpdateParam PreviousTier = new("PreviousTier");

    public static readonly TypeUpdateParam EnableCrossNamespace = new("EnableCrossNamespace");

    public static readonly TypeUpdateParam DisabledServices = new("DisabledServices");

    public static readonly TypeUpdateParam WarmPoolEnabled = new("WarmPoolEnabled");

    public static readonly TypeUpdateParam WarmPoolMaxGroupPreparedCapacity = new("WarmPoolMaxGroupPreparedCapacity");

    public static readonly TypeUpdateParam WarmPoolMinSize = new("WarmPoolMinSize");

    public static readonly TypeUpdateParam WarmPoolState = new("WarmPoolState");

    public static readonly TypeUpdateParam WarmPoolReuseOnScaleIn = new("WarmPoolReuseOnScaleIn");

    public static readonly TypeUpdateParam ControlPlaneEgressMode = new("ControlPlaneEgressMode");

    public static readonly TypeUpdateParam KubeApiServerConfig = new("KubeApiServerConfig");

    public static readonly TypeUpdateParam KubeSchedulerConfig = new("KubeSchedulerConfig");

    public static readonly TypeUpdateParam KubeControllerManagerConfig = new("KubeControllerManagerConfig");

    public static readonly TypeUpdateParam ActiveCertificateAuthority = new("ActiveCertificateAuthority");

    public static readonly TypeUpdateParam TrustedCertificateAuthorities = new("TrustedCertificateAuthorities");

    public static readonly TypeUpdateParam CertificateAuthorityId = new("CertificateAuthorityId");

    public static readonly TypeUpdateParam SigningStatus = new("SigningStatus");

    public TResult Match<TResult>(Func<TResult> onVersion,
        Func<TResult> onPlatformVersion,
        Func<TResult> onEndpointPrivateAccess,
        Func<TResult> onEndpointPublicAccess,
        Func<TResult> onClusterLogging,
        Func<TResult> onDesiredSize,
        Func<TResult> onLabelsToAdd,
        Func<TResult> onLabelsToRemove,
        Func<TResult> onTaintsToAdd,
        Func<TResult> onTaintsToRemove,
        Func<TResult> onMaxSize,
        Func<TResult> onMinSize,
        Func<TResult> onReleaseVersion,
        Func<TResult> onPublicAccessCidrs,
        Func<TResult> onLaunchTemplateName,
        Func<TResult> onLaunchTemplateVersion,
        Func<TResult> onIdentityProviderConfig,
        Func<TResult> onEncryptionConfig,
        Func<TResult> onAddonVersion,
        Func<TResult> onServiceAccountRoleArn,
        Func<TResult> onResolveConflicts,
        Func<TResult> onMaxUnavailable,
        Func<TResult> onMaxUnavailablePercentage,
        Func<TResult> onNodeRepairEnabled,
        Func<TResult> onUpdateStrategy,
        Func<TResult> onConfigurationValues,
        Func<TResult> onSecurityGroups,
        Func<TResult> onSubnets,
        Func<TResult> onAuthenticationMode,
        Func<TResult> onPodIdentityAssociations,
        Func<TResult> onUpgradePolicy,
        Func<TResult> onZonalShiftConfig,
        Func<TResult> onComputeConfig,
        Func<TResult> onStorageConfig,
        Func<TResult> onKubernetesNetworkConfig,
        Func<TResult> onRemoteNetworkConfig,
        Func<TResult> onDeletionProtection,
        Func<TResult> onNodeRepairConfig,
        Func<TResult> onRoleArn,
        Func<TResult> onRoleMappingsToAddOrUpdate,
        Func<TResult> onRoleMappingsToRemove,
        Func<TResult> onNetworkAccess,
        Func<TResult> onVendedLogs,
        Func<TResult> onUpdatedTier,
        Func<TResult> onPreviousTier,
        Func<TResult> onEnableCrossNamespace,
        Func<TResult> onDisabledServices,
        Func<TResult> onWarmPoolEnabled,
        Func<TResult> onWarmPoolMaxGroupPreparedCapacity,
        Func<TResult> onWarmPoolMinSize,
        Func<TResult> onWarmPoolState,
        Func<TResult> onWarmPoolReuseOnScaleIn,
        Func<TResult> onControlPlaneEgressMode,
        Func<TResult> onKubeApiServerConfig,
        Func<TResult> onKubeSchedulerConfig,
        Func<TResult> onKubeControllerManagerConfig,
        Func<TResult> onActiveCertificateAuthority,
        Func<TResult> onTrustedCertificateAuthorities,
        Func<TResult> onCertificateAuthorityId,
        Func<TResult> onSigningStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Version => onVersion(),
            _ when this == PlatformVersion => onPlatformVersion(),
            _ when this == EndpointPrivateAccess => onEndpointPrivateAccess(),
            _ when this == EndpointPublicAccess => onEndpointPublicAccess(),
            _ when this == ClusterLogging => onClusterLogging(),
            _ when this == DesiredSize => onDesiredSize(),
            _ when this == LabelsToAdd => onLabelsToAdd(),
            _ when this == LabelsToRemove => onLabelsToRemove(),
            _ when this == TaintsToAdd => onTaintsToAdd(),
            _ when this == TaintsToRemove => onTaintsToRemove(),
            _ when this == MaxSize => onMaxSize(),
            _ when this == MinSize => onMinSize(),
            _ when this == ReleaseVersion => onReleaseVersion(),
            _ when this == PublicAccessCidrs => onPublicAccessCidrs(),
            _ when this == LaunchTemplateName => onLaunchTemplateName(),
            _ when this == LaunchTemplateVersion => onLaunchTemplateVersion(),
            _ when this == IdentityProviderConfig => onIdentityProviderConfig(),
            _ when this == EncryptionConfig => onEncryptionConfig(),
            _ when this == AddonVersion => onAddonVersion(),
            _ when this == ServiceAccountRoleArn => onServiceAccountRoleArn(),
            _ when this == ResolveConflicts => onResolveConflicts(),
            _ when this == MaxUnavailable => onMaxUnavailable(),
            _ when this == MaxUnavailablePercentage => onMaxUnavailablePercentage(),
            _ when this == NodeRepairEnabled => onNodeRepairEnabled(),
            _ when this == UpdateStrategy => onUpdateStrategy(),
            _ when this == ConfigurationValues => onConfigurationValues(),
            _ when this == SecurityGroups => onSecurityGroups(),
            _ when this == Subnets => onSubnets(),
            _ when this == AuthenticationMode => onAuthenticationMode(),
            _ when this == PodIdentityAssociations => onPodIdentityAssociations(),
            _ when this == UpgradePolicy => onUpgradePolicy(),
            _ when this == ZonalShiftConfig => onZonalShiftConfig(),
            _ when this == ComputeConfig => onComputeConfig(),
            _ when this == StorageConfig => onStorageConfig(),
            _ when this == KubernetesNetworkConfig => onKubernetesNetworkConfig(),
            _ when this == RemoteNetworkConfig => onRemoteNetworkConfig(),
            _ when this == DeletionProtection => onDeletionProtection(),
            _ when this == NodeRepairConfig => onNodeRepairConfig(),
            _ when this == RoleArn => onRoleArn(),
            _ when this == RoleMappingsToAddOrUpdate => onRoleMappingsToAddOrUpdate(),
            _ when this == RoleMappingsToRemove => onRoleMappingsToRemove(),
            _ when this == NetworkAccess => onNetworkAccess(),
            _ when this == VendedLogs => onVendedLogs(),
            _ when this == UpdatedTier => onUpdatedTier(),
            _ when this == PreviousTier => onPreviousTier(),
            _ when this == EnableCrossNamespace => onEnableCrossNamespace(),
            _ when this == DisabledServices => onDisabledServices(),
            _ when this == WarmPoolEnabled => onWarmPoolEnabled(),
            _ when this == WarmPoolMaxGroupPreparedCapacity => onWarmPoolMaxGroupPreparedCapacity(),
            _ when this == WarmPoolMinSize => onWarmPoolMinSize(),
            _ when this == WarmPoolState => onWarmPoolState(),
            _ when this == WarmPoolReuseOnScaleIn => onWarmPoolReuseOnScaleIn(),
            _ when this == ControlPlaneEgressMode => onControlPlaneEgressMode(),
            _ when this == KubeApiServerConfig => onKubeApiServerConfig(),
            _ when this == KubeSchedulerConfig => onKubeSchedulerConfig(),
            _ when this == KubeControllerManagerConfig => onKubeControllerManagerConfig(),
            _ when this == ActiveCertificateAuthority => onActiveCertificateAuthority(),
            _ when this == TrustedCertificateAuthorities => onTrustedCertificateAuthorities(),
            _ when this == CertificateAuthorityId => onCertificateAuthorityId(),
            _ when this == SigningStatus => onSigningStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onVersion,
        Action onPlatformVersion,
        Action onEndpointPrivateAccess,
        Action onEndpointPublicAccess,
        Action onClusterLogging,
        Action onDesiredSize,
        Action onLabelsToAdd,
        Action onLabelsToRemove,
        Action onTaintsToAdd,
        Action onTaintsToRemove,
        Action onMaxSize,
        Action onMinSize,
        Action onReleaseVersion,
        Action onPublicAccessCidrs,
        Action onLaunchTemplateName,
        Action onLaunchTemplateVersion,
        Action onIdentityProviderConfig,
        Action onEncryptionConfig,
        Action onAddonVersion,
        Action onServiceAccountRoleArn,
        Action onResolveConflicts,
        Action onMaxUnavailable,
        Action onMaxUnavailablePercentage,
        Action onNodeRepairEnabled,
        Action onUpdateStrategy,
        Action onConfigurationValues,
        Action onSecurityGroups,
        Action onSubnets,
        Action onAuthenticationMode,
        Action onPodIdentityAssociations,
        Action onUpgradePolicy,
        Action onZonalShiftConfig,
        Action onComputeConfig,
        Action onStorageConfig,
        Action onKubernetesNetworkConfig,
        Action onRemoteNetworkConfig,
        Action onDeletionProtection,
        Action onNodeRepairConfig,
        Action onRoleArn,
        Action onRoleMappingsToAddOrUpdate,
        Action onRoleMappingsToRemove,
        Action onNetworkAccess,
        Action onVendedLogs,
        Action onUpdatedTier,
        Action onPreviousTier,
        Action onEnableCrossNamespace,
        Action onDisabledServices,
        Action onWarmPoolEnabled,
        Action onWarmPoolMaxGroupPreparedCapacity,
        Action onWarmPoolMinSize,
        Action onWarmPoolState,
        Action onWarmPoolReuseOnScaleIn,
        Action onControlPlaneEgressMode,
        Action onKubeApiServerConfig,
        Action onKubeSchedulerConfig,
        Action onKubeControllerManagerConfig,
        Action onActiveCertificateAuthority,
        Action onTrustedCertificateAuthorities,
        Action onCertificateAuthorityId,
        Action onSigningStatus,
        Action<string> otherwise)
    {
        if (this == Version) onVersion();
        else if (this == PlatformVersion) onPlatformVersion();
        else if (this == EndpointPrivateAccess) onEndpointPrivateAccess();
        else if (this == EndpointPublicAccess) onEndpointPublicAccess();
        else if (this == ClusterLogging) onClusterLogging();
        else if (this == DesiredSize) onDesiredSize();
        else if (this == LabelsToAdd) onLabelsToAdd();
        else if (this == LabelsToRemove) onLabelsToRemove();
        else if (this == TaintsToAdd) onTaintsToAdd();
        else if (this == TaintsToRemove) onTaintsToRemove();
        else if (this == MaxSize) onMaxSize();
        else if (this == MinSize) onMinSize();
        else if (this == ReleaseVersion) onReleaseVersion();
        else if (this == PublicAccessCidrs) onPublicAccessCidrs();
        else if (this == LaunchTemplateName) onLaunchTemplateName();
        else if (this == LaunchTemplateVersion) onLaunchTemplateVersion();
        else if (this == IdentityProviderConfig) onIdentityProviderConfig();
        else if (this == EncryptionConfig) onEncryptionConfig();
        else if (this == AddonVersion) onAddonVersion();
        else if (this == ServiceAccountRoleArn) onServiceAccountRoleArn();
        else if (this == ResolveConflicts) onResolveConflicts();
        else if (this == MaxUnavailable) onMaxUnavailable();
        else if (this == MaxUnavailablePercentage) onMaxUnavailablePercentage();
        else if (this == NodeRepairEnabled) onNodeRepairEnabled();
        else if (this == UpdateStrategy) onUpdateStrategy();
        else if (this == ConfigurationValues) onConfigurationValues();
        else if (this == SecurityGroups) onSecurityGroups();
        else if (this == Subnets) onSubnets();
        else if (this == AuthenticationMode) onAuthenticationMode();
        else if (this == PodIdentityAssociations) onPodIdentityAssociations();
        else if (this == UpgradePolicy) onUpgradePolicy();
        else if (this == ZonalShiftConfig) onZonalShiftConfig();
        else if (this == ComputeConfig) onComputeConfig();
        else if (this == StorageConfig) onStorageConfig();
        else if (this == KubernetesNetworkConfig) onKubernetesNetworkConfig();
        else if (this == RemoteNetworkConfig) onRemoteNetworkConfig();
        else if (this == DeletionProtection) onDeletionProtection();
        else if (this == NodeRepairConfig) onNodeRepairConfig();
        else if (this == RoleArn) onRoleArn();
        else if (this == RoleMappingsToAddOrUpdate) onRoleMappingsToAddOrUpdate();
        else if (this == RoleMappingsToRemove) onRoleMappingsToRemove();
        else if (this == NetworkAccess) onNetworkAccess();
        else if (this == VendedLogs) onVendedLogs();
        else if (this == UpdatedTier) onUpdatedTier();
        else if (this == PreviousTier) onPreviousTier();
        else if (this == EnableCrossNamespace) onEnableCrossNamespace();
        else if (this == DisabledServices) onDisabledServices();
        else if (this == WarmPoolEnabled) onWarmPoolEnabled();
        else if (this == WarmPoolMaxGroupPreparedCapacity) onWarmPoolMaxGroupPreparedCapacity();
        else if (this == WarmPoolMinSize) onWarmPoolMinSize();
        else if (this == WarmPoolState) onWarmPoolState();
        else if (this == WarmPoolReuseOnScaleIn) onWarmPoolReuseOnScaleIn();
        else if (this == ControlPlaneEgressMode) onControlPlaneEgressMode();
        else if (this == KubeApiServerConfig) onKubeApiServerConfig();
        else if (this == KubeSchedulerConfig) onKubeSchedulerConfig();
        else if (this == KubeControllerManagerConfig) onKubeControllerManagerConfig();
        else if (this == ActiveCertificateAuthority) onActiveCertificateAuthority();
        else if (this == TrustedCertificateAuthorities) onTrustedCertificateAuthorities();
        else if (this == CertificateAuthorityId) onCertificateAuthorityId();
        else if (this == SigningStatus) onSigningStatus();
        else otherwise(Value);
    }
}
