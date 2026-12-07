using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// A brief description of the error. SubnetNotFound: We couldn't find one of the subnets associated with the cluster. SecurityGroupNotFound: We couldn't find one of the security groups associated with the cluster. EniLimitReached: You have reached the elastic network interface limit for your account. IpNotAvailable: A subnet associated with the cluster doesn't have any available IP addresses. AccessDenied: You don't have permissions to perform the specified operation. OperationNotPermitted: The service role associated with the cluster doesn't have the required access permissions for Amazon EKS. V
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode SubnetNotFound = new("SubnetNotFound");

    public static readonly ErrorCode SecurityGroupNotFound = new("SecurityGroupNotFound");

    public static readonly ErrorCode EniLimitReached = new("EniLimitReached");

    public static readonly ErrorCode IpNotAvailable = new("IpNotAvailable");

    public static readonly ErrorCode AccessDenied = new("AccessDenied");

    public static readonly ErrorCode OperationNotPermitted = new("OperationNotPermitted");

    public static readonly ErrorCode VpcIdNotFound = new("VpcIdNotFound");

    public static readonly ErrorCode Unknown = new("Unknown");

    public static readonly ErrorCode NodeCreationFailure = new("NodeCreationFailure");

    public static readonly ErrorCode PodEvictionFailure = new("PodEvictionFailure");

    public static readonly ErrorCode InsufficientFreeAddresses = new("InsufficientFreeAddresses");

    public static readonly ErrorCode ClusterUnreachable = new("ClusterUnreachable");

    public static readonly ErrorCode InsufficientNumberOfReplicas = new("InsufficientNumberOfReplicas");

    public static readonly ErrorCode ConfigurationConflict = new("ConfigurationConflict");

    public static readonly ErrorCode AdmissionRequestDenied = new("AdmissionRequestDenied");

    public static readonly ErrorCode UnsupportedAddonModification = new("UnsupportedAddonModification");

    public static readonly ErrorCode K8SResourceNotFound = new("K8sResourceNotFound");

    public TResult Match<TResult>(Func<TResult> onSubnetNotFound,
        Func<TResult> onSecurityGroupNotFound,
        Func<TResult> onEniLimitReached,
        Func<TResult> onIpNotAvailable,
        Func<TResult> onAccessDenied,
        Func<TResult> onOperationNotPermitted,
        Func<TResult> onVpcIdNotFound,
        Func<TResult> onUnknown,
        Func<TResult> onNodeCreationFailure,
        Func<TResult> onPodEvictionFailure,
        Func<TResult> onInsufficientFreeAddresses,
        Func<TResult> onClusterUnreachable,
        Func<TResult> onInsufficientNumberOfReplicas,
        Func<TResult> onConfigurationConflict,
        Func<TResult> onAdmissionRequestDenied,
        Func<TResult> onUnsupportedAddonModification,
        Func<TResult> onK8SResourceNotFound,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SubnetNotFound => onSubnetNotFound(),
            _ when this == SecurityGroupNotFound => onSecurityGroupNotFound(),
            _ when this == EniLimitReached => onEniLimitReached(),
            _ when this == IpNotAvailable => onIpNotAvailable(),
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == OperationNotPermitted => onOperationNotPermitted(),
            _ when this == VpcIdNotFound => onVpcIdNotFound(),
            _ when this == Unknown => onUnknown(),
            _ when this == NodeCreationFailure => onNodeCreationFailure(),
            _ when this == PodEvictionFailure => onPodEvictionFailure(),
            _ when this == InsufficientFreeAddresses => onInsufficientFreeAddresses(),
            _ when this == ClusterUnreachable => onClusterUnreachable(),
            _ when this == InsufficientNumberOfReplicas => onInsufficientNumberOfReplicas(),
            _ when this == ConfigurationConflict => onConfigurationConflict(),
            _ when this == AdmissionRequestDenied => onAdmissionRequestDenied(),
            _ when this == UnsupportedAddonModification => onUnsupportedAddonModification(),
            _ when this == K8SResourceNotFound => onK8SResourceNotFound(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubnetNotFound,
        Action onSecurityGroupNotFound,
        Action onEniLimitReached,
        Action onIpNotAvailable,
        Action onAccessDenied,
        Action onOperationNotPermitted,
        Action onVpcIdNotFound,
        Action onUnknown,
        Action onNodeCreationFailure,
        Action onPodEvictionFailure,
        Action onInsufficientFreeAddresses,
        Action onClusterUnreachable,
        Action onInsufficientNumberOfReplicas,
        Action onConfigurationConflict,
        Action onAdmissionRequestDenied,
        Action onUnsupportedAddonModification,
        Action onK8SResourceNotFound,
        Action<string> otherwise)
    {
        if (this == SubnetNotFound) onSubnetNotFound();
        else if (this == SecurityGroupNotFound) onSecurityGroupNotFound();
        else if (this == EniLimitReached) onEniLimitReached();
        else if (this == IpNotAvailable) onIpNotAvailable();
        else if (this == AccessDenied) onAccessDenied();
        else if (this == OperationNotPermitted) onOperationNotPermitted();
        else if (this == VpcIdNotFound) onVpcIdNotFound();
        else if (this == Unknown) onUnknown();
        else if (this == NodeCreationFailure) onNodeCreationFailure();
        else if (this == PodEvictionFailure) onPodEvictionFailure();
        else if (this == InsufficientFreeAddresses) onInsufficientFreeAddresses();
        else if (this == ClusterUnreachable) onClusterUnreachable();
        else if (this == InsufficientNumberOfReplicas) onInsufficientNumberOfReplicas();
        else if (this == ConfigurationConflict) onConfigurationConflict();
        else if (this == AdmissionRequestDenied) onAdmissionRequestDenied();
        else if (this == UnsupportedAddonModification) onUnsupportedAddonModification();
        else if (this == K8SResourceNotFound) onK8SResourceNotFound();
        else otherwise(Value);
    }
}
