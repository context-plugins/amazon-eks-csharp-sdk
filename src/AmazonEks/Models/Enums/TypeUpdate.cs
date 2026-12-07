using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The type of the update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeUpdate>))]
public sealed class TypeUpdate : OpenStringEnum<TypeUpdate>
{
    private TypeUpdate(string value) : base(value)
    {
    }

    public static readonly TypeUpdate VersionUpdate = new("VersionUpdate");

    public static readonly TypeUpdate EndpointAccessUpdate = new("EndpointAccessUpdate");

    public static readonly TypeUpdate LoggingUpdate = new("LoggingUpdate");

    public static readonly TypeUpdate ConfigUpdate = new("ConfigUpdate");

    public static readonly TypeUpdate AssociateIdentityProviderConfig = new("AssociateIdentityProviderConfig");

    public static readonly TypeUpdate DisassociateIdentityProviderConfig = new("DisassociateIdentityProviderConfig");

    public static readonly TypeUpdate AssociateEncryptionConfig = new("AssociateEncryptionConfig");

    public static readonly TypeUpdate AddonUpdate = new("AddonUpdate");

    public static readonly TypeUpdate VpcConfigUpdate = new("VpcConfigUpdate");

    public static readonly TypeUpdate AccessConfigUpdate = new("AccessConfigUpdate");

    public static readonly TypeUpdate UpgradePolicyUpdate = new("UpgradePolicyUpdate");

    public static readonly TypeUpdate ZonalShiftConfigUpdate = new("ZonalShiftConfigUpdate");

    public static readonly TypeUpdate AutoModeUpdate = new("AutoModeUpdate");

    public static readonly TypeUpdate RemoteNetworkConfigUpdate = new("RemoteNetworkConfigUpdate");

    public static readonly TypeUpdate DeletionProtectionUpdate = new("DeletionProtectionUpdate");

    public static readonly TypeUpdate CapabilityUpdate = new("CapabilityUpdate");

    public static readonly TypeUpdate ControlPlaneScalingConfigUpdate = new("ControlPlaneScalingConfigUpdate");

    public static readonly TypeUpdate VendedLogsUpdate = new("VendedLogsUpdate");

    public static readonly TypeUpdate ControlPlaneEgressUpdate = new("ControlPlaneEgressUpdate");

    public static readonly TypeUpdate VersionRollback = new("VersionRollback");

    public static readonly TypeUpdate ControlPlaneComponentConfigUpdate = new("ControlPlaneComponentConfigUpdate");

    public static readonly TypeUpdate CertificateAuthorityUpdate = new("CertificateAuthorityUpdate");

    public TResult Match<TResult>(Func<TResult> onVersionUpdate,
        Func<TResult> onEndpointAccessUpdate,
        Func<TResult> onLoggingUpdate,
        Func<TResult> onConfigUpdate,
        Func<TResult> onAssociateIdentityProviderConfig,
        Func<TResult> onDisassociateIdentityProviderConfig,
        Func<TResult> onAssociateEncryptionConfig,
        Func<TResult> onAddonUpdate,
        Func<TResult> onVpcConfigUpdate,
        Func<TResult> onAccessConfigUpdate,
        Func<TResult> onUpgradePolicyUpdate,
        Func<TResult> onZonalShiftConfigUpdate,
        Func<TResult> onAutoModeUpdate,
        Func<TResult> onRemoteNetworkConfigUpdate,
        Func<TResult> onDeletionProtectionUpdate,
        Func<TResult> onCapabilityUpdate,
        Func<TResult> onControlPlaneScalingConfigUpdate,
        Func<TResult> onVendedLogsUpdate,
        Func<TResult> onControlPlaneEgressUpdate,
        Func<TResult> onVersionRollback,
        Func<TResult> onControlPlaneComponentConfigUpdate,
        Func<TResult> onCertificateAuthorityUpdate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VersionUpdate => onVersionUpdate(),
            _ when this == EndpointAccessUpdate => onEndpointAccessUpdate(),
            _ when this == LoggingUpdate => onLoggingUpdate(),
            _ when this == ConfigUpdate => onConfigUpdate(),
            _ when this == AssociateIdentityProviderConfig => onAssociateIdentityProviderConfig(),
            _ when this == DisassociateIdentityProviderConfig => onDisassociateIdentityProviderConfig(),
            _ when this == AssociateEncryptionConfig => onAssociateEncryptionConfig(),
            _ when this == AddonUpdate => onAddonUpdate(),
            _ when this == VpcConfigUpdate => onVpcConfigUpdate(),
            _ when this == AccessConfigUpdate => onAccessConfigUpdate(),
            _ when this == UpgradePolicyUpdate => onUpgradePolicyUpdate(),
            _ when this == ZonalShiftConfigUpdate => onZonalShiftConfigUpdate(),
            _ when this == AutoModeUpdate => onAutoModeUpdate(),
            _ when this == RemoteNetworkConfigUpdate => onRemoteNetworkConfigUpdate(),
            _ when this == DeletionProtectionUpdate => onDeletionProtectionUpdate(),
            _ when this == CapabilityUpdate => onCapabilityUpdate(),
            _ when this == ControlPlaneScalingConfigUpdate => onControlPlaneScalingConfigUpdate(),
            _ when this == VendedLogsUpdate => onVendedLogsUpdate(),
            _ when this == ControlPlaneEgressUpdate => onControlPlaneEgressUpdate(),
            _ when this == VersionRollback => onVersionRollback(),
            _ when this == ControlPlaneComponentConfigUpdate => onControlPlaneComponentConfigUpdate(),
            _ when this == CertificateAuthorityUpdate => onCertificateAuthorityUpdate(),
            _ => otherwise(Value)
        };

    public void Match(Action onVersionUpdate,
        Action onEndpointAccessUpdate,
        Action onLoggingUpdate,
        Action onConfigUpdate,
        Action onAssociateIdentityProviderConfig,
        Action onDisassociateIdentityProviderConfig,
        Action onAssociateEncryptionConfig,
        Action onAddonUpdate,
        Action onVpcConfigUpdate,
        Action onAccessConfigUpdate,
        Action onUpgradePolicyUpdate,
        Action onZonalShiftConfigUpdate,
        Action onAutoModeUpdate,
        Action onRemoteNetworkConfigUpdate,
        Action onDeletionProtectionUpdate,
        Action onCapabilityUpdate,
        Action onControlPlaneScalingConfigUpdate,
        Action onVendedLogsUpdate,
        Action onControlPlaneEgressUpdate,
        Action onVersionRollback,
        Action onControlPlaneComponentConfigUpdate,
        Action onCertificateAuthorityUpdate,
        Action<string> otherwise)
    {
        if (this == VersionUpdate) onVersionUpdate();
        else if (this == EndpointAccessUpdate) onEndpointAccessUpdate();
        else if (this == LoggingUpdate) onLoggingUpdate();
        else if (this == ConfigUpdate) onConfigUpdate();
        else if (this == AssociateIdentityProviderConfig) onAssociateIdentityProviderConfig();
        else if (this == DisassociateIdentityProviderConfig) onDisassociateIdentityProviderConfig();
        else if (this == AssociateEncryptionConfig) onAssociateEncryptionConfig();
        else if (this == AddonUpdate) onAddonUpdate();
        else if (this == VpcConfigUpdate) onVpcConfigUpdate();
        else if (this == AccessConfigUpdate) onAccessConfigUpdate();
        else if (this == UpgradePolicyUpdate) onUpgradePolicyUpdate();
        else if (this == ZonalShiftConfigUpdate) onZonalShiftConfigUpdate();
        else if (this == AutoModeUpdate) onAutoModeUpdate();
        else if (this == RemoteNetworkConfigUpdate) onRemoteNetworkConfigUpdate();
        else if (this == DeletionProtectionUpdate) onDeletionProtectionUpdate();
        else if (this == CapabilityUpdate) onCapabilityUpdate();
        else if (this == ControlPlaneScalingConfigUpdate) onControlPlaneScalingConfigUpdate();
        else if (this == VendedLogsUpdate) onVendedLogsUpdate();
        else if (this == ControlPlaneEgressUpdate) onControlPlaneEgressUpdate();
        else if (this == VersionRollback) onVersionRollback();
        else if (this == ControlPlaneComponentConfigUpdate) onControlPlaneComponentConfigUpdate();
        else if (this == CertificateAuthorityUpdate) onCertificateAuthorityUpdate();
        else otherwise(Value);
    }
}
