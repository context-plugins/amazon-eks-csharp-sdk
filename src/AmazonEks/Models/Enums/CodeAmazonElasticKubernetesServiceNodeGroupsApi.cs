using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// A brief description of the error. AccessDenied: Amazon EKS or one or more of your managed nodes is failing to authenticate or authorize with your Kubernetes cluster API server. AsgInstanceLaunchFailures: Your Auto Scaling group is experiencing failures while attempting to launch instances. AutoScalingGroupNotFound: We couldn't find the Auto Scaling group associated with the managed node group. You may be able to recreate an Auto Scaling group with the same settings to recover. ClusterUnreachable: Amazon EKS or one or more of your managed nodes is unable to to communicate with your Kubernetes c
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticKubernetesServiceNodeGroupsApi>))]
public sealed class CodeAmazonElasticKubernetesServiceNodeGroupsApi : OpenStringEnum<CodeAmazonElasticKubernetesServiceNodeGroupsApi>
{
    private CodeAmazonElasticKubernetesServiceNodeGroupsApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi AutoScalingGroupNotFound = new(
        "AutoScalingGroupNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi AutoScalingGroupInvalidConfiguration = new(
        "AutoScalingGroupInvalidConfiguration");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Ec2SecurityGroupNotFound = new(
        "Ec2SecurityGroupNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Ec2SecurityGroupDeletionFailure = new(
        "Ec2SecurityGroupDeletionFailure");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Ec2LaunchTemplateNotFound = new(
        "Ec2LaunchTemplateNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Ec2LaunchTemplateVersionMismatch = new(
        "Ec2LaunchTemplateVersionMismatch");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Ec2SubnetNotFound = new("Ec2SubnetNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Ec2SubnetInvalidConfiguration = new(
        "Ec2SubnetInvalidConfiguration");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi IamInstanceProfileNotFound = new(
        "IamInstanceProfileNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Ec2SubnetMissingIpv6Assignment = new(
        "Ec2SubnetMissingIpv6Assignment");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi IamLimitExceeded = new("IamLimitExceeded");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi IamNodeRoleNotFound = new(
        "IamNodeRoleNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi NodeCreationFailure = new(
        "NodeCreationFailure");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi AsgInstanceLaunchFailures = new(
        "AsgInstanceLaunchFailures");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi InstanceLimitExceeded = new(
        "InstanceLimitExceeded");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi InsufficientFreeAddresses = new(
        "InsufficientFreeAddresses");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi AccessDenied = new("AccessDenied");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi InternalFailure = new("InternalFailure");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi ClusterUnreachable = new(
        "ClusterUnreachable");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi AmiIdNotFound = new("AmiIdNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi AutoScalingGroupOptInRequired = new(
        "AutoScalingGroupOptInRequired");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi AutoScalingGroupRateLimitExceeded = new(
        "AutoScalingGroupRateLimitExceeded");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Ec2LaunchTemplateDeletionFailure = new(
        "Ec2LaunchTemplateDeletionFailure");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Ec2LaunchTemplateInvalidConfiguration = new(
        "Ec2LaunchTemplateInvalidConfiguration");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Ec2LaunchTemplateMaxLimitExceeded = new(
        "Ec2LaunchTemplateMaxLimitExceeded");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Ec2SubnetListTooLong = new(
        "Ec2SubnetListTooLong");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi IamThrottling = new("IamThrottling");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi NodeTerminationFailure = new(
        "NodeTerminationFailure");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi PodEvictionFailure = new(
        "PodEvictionFailure");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi SourceEc2LaunchTemplateNotFound = new(
        "SourceEc2LaunchTemplateNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi LimitExceeded = new("LimitExceeded");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Unknown = new("Unknown");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi AutoScalingGroupInstanceRefreshActive = new(
        "AutoScalingGroupInstanceRefreshActive");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi KubernetesLabelInvalid = new(
        "KubernetesLabelInvalid");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Ec2LaunchTemplateVersionMaxLimitExceeded = new(
        "Ec2LaunchTemplateVersionMaxLimitExceeded");

    public static readonly CodeAmazonElasticKubernetesServiceNodeGroupsApi Ec2InstanceTypeDoesNotExist = new(
        "Ec2InstanceTypeDoesNotExist");

    public TResult Match<TResult>(Func<TResult> onAutoScalingGroupNotFound,
        Func<TResult> onAutoScalingGroupInvalidConfiguration,
        Func<TResult> onEc2SecurityGroupNotFound,
        Func<TResult> onEc2SecurityGroupDeletionFailure,
        Func<TResult> onEc2LaunchTemplateNotFound,
        Func<TResult> onEc2LaunchTemplateVersionMismatch,
        Func<TResult> onEc2SubnetNotFound,
        Func<TResult> onEc2SubnetInvalidConfiguration,
        Func<TResult> onIamInstanceProfileNotFound,
        Func<TResult> onEc2SubnetMissingIpv6Assignment,
        Func<TResult> onIamLimitExceeded,
        Func<TResult> onIamNodeRoleNotFound,
        Func<TResult> onNodeCreationFailure,
        Func<TResult> onAsgInstanceLaunchFailures,
        Func<TResult> onInstanceLimitExceeded,
        Func<TResult> onInsufficientFreeAddresses,
        Func<TResult> onAccessDenied,
        Func<TResult> onInternalFailure,
        Func<TResult> onClusterUnreachable,
        Func<TResult> onAmiIdNotFound,
        Func<TResult> onAutoScalingGroupOptInRequired,
        Func<TResult> onAutoScalingGroupRateLimitExceeded,
        Func<TResult> onEc2LaunchTemplateDeletionFailure,
        Func<TResult> onEc2LaunchTemplateInvalidConfiguration,
        Func<TResult> onEc2LaunchTemplateMaxLimitExceeded,
        Func<TResult> onEc2SubnetListTooLong,
        Func<TResult> onIamThrottling,
        Func<TResult> onNodeTerminationFailure,
        Func<TResult> onPodEvictionFailure,
        Func<TResult> onSourceEc2LaunchTemplateNotFound,
        Func<TResult> onLimitExceeded,
        Func<TResult> onUnknown,
        Func<TResult> onAutoScalingGroupInstanceRefreshActive,
        Func<TResult> onKubernetesLabelInvalid,
        Func<TResult> onEc2LaunchTemplateVersionMaxLimitExceeded,
        Func<TResult> onEc2InstanceTypeDoesNotExist,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AutoScalingGroupNotFound => onAutoScalingGroupNotFound(),
            _ when this == AutoScalingGroupInvalidConfiguration => onAutoScalingGroupInvalidConfiguration(),
            _ when this == Ec2SecurityGroupNotFound => onEc2SecurityGroupNotFound(),
            _ when this == Ec2SecurityGroupDeletionFailure => onEc2SecurityGroupDeletionFailure(),
            _ when this == Ec2LaunchTemplateNotFound => onEc2LaunchTemplateNotFound(),
            _ when this == Ec2LaunchTemplateVersionMismatch => onEc2LaunchTemplateVersionMismatch(),
            _ when this == Ec2SubnetNotFound => onEc2SubnetNotFound(),
            _ when this == Ec2SubnetInvalidConfiguration => onEc2SubnetInvalidConfiguration(),
            _ when this == IamInstanceProfileNotFound => onIamInstanceProfileNotFound(),
            _ when this == Ec2SubnetMissingIpv6Assignment => onEc2SubnetMissingIpv6Assignment(),
            _ when this == IamLimitExceeded => onIamLimitExceeded(),
            _ when this == IamNodeRoleNotFound => onIamNodeRoleNotFound(),
            _ when this == NodeCreationFailure => onNodeCreationFailure(),
            _ when this == AsgInstanceLaunchFailures => onAsgInstanceLaunchFailures(),
            _ when this == InstanceLimitExceeded => onInstanceLimitExceeded(),
            _ when this == InsufficientFreeAddresses => onInsufficientFreeAddresses(),
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == InternalFailure => onInternalFailure(),
            _ when this == ClusterUnreachable => onClusterUnreachable(),
            _ when this == AmiIdNotFound => onAmiIdNotFound(),
            _ when this == AutoScalingGroupOptInRequired => onAutoScalingGroupOptInRequired(),
            _ when this == AutoScalingGroupRateLimitExceeded => onAutoScalingGroupRateLimitExceeded(),
            _ when this == Ec2LaunchTemplateDeletionFailure => onEc2LaunchTemplateDeletionFailure(),
            _ when this == Ec2LaunchTemplateInvalidConfiguration => onEc2LaunchTemplateInvalidConfiguration(),
            _ when this == Ec2LaunchTemplateMaxLimitExceeded => onEc2LaunchTemplateMaxLimitExceeded(),
            _ when this == Ec2SubnetListTooLong => onEc2SubnetListTooLong(),
            _ when this == IamThrottling => onIamThrottling(),
            _ when this == NodeTerminationFailure => onNodeTerminationFailure(),
            _ when this == PodEvictionFailure => onPodEvictionFailure(),
            _ when this == SourceEc2LaunchTemplateNotFound => onSourceEc2LaunchTemplateNotFound(),
            _ when this == LimitExceeded => onLimitExceeded(),
            _ when this == Unknown => onUnknown(),
            _ when this == AutoScalingGroupInstanceRefreshActive => onAutoScalingGroupInstanceRefreshActive(),
            _ when this == KubernetesLabelInvalid => onKubernetesLabelInvalid(),
            _ when this == Ec2LaunchTemplateVersionMaxLimitExceeded => onEc2LaunchTemplateVersionMaxLimitExceeded(),
            _ when this == Ec2InstanceTypeDoesNotExist => onEc2InstanceTypeDoesNotExist(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutoScalingGroupNotFound,
        Action onAutoScalingGroupInvalidConfiguration,
        Action onEc2SecurityGroupNotFound,
        Action onEc2SecurityGroupDeletionFailure,
        Action onEc2LaunchTemplateNotFound,
        Action onEc2LaunchTemplateVersionMismatch,
        Action onEc2SubnetNotFound,
        Action onEc2SubnetInvalidConfiguration,
        Action onIamInstanceProfileNotFound,
        Action onEc2SubnetMissingIpv6Assignment,
        Action onIamLimitExceeded,
        Action onIamNodeRoleNotFound,
        Action onNodeCreationFailure,
        Action onAsgInstanceLaunchFailures,
        Action onInstanceLimitExceeded,
        Action onInsufficientFreeAddresses,
        Action onAccessDenied,
        Action onInternalFailure,
        Action onClusterUnreachable,
        Action onAmiIdNotFound,
        Action onAutoScalingGroupOptInRequired,
        Action onAutoScalingGroupRateLimitExceeded,
        Action onEc2LaunchTemplateDeletionFailure,
        Action onEc2LaunchTemplateInvalidConfiguration,
        Action onEc2LaunchTemplateMaxLimitExceeded,
        Action onEc2SubnetListTooLong,
        Action onIamThrottling,
        Action onNodeTerminationFailure,
        Action onPodEvictionFailure,
        Action onSourceEc2LaunchTemplateNotFound,
        Action onLimitExceeded,
        Action onUnknown,
        Action onAutoScalingGroupInstanceRefreshActive,
        Action onKubernetesLabelInvalid,
        Action onEc2LaunchTemplateVersionMaxLimitExceeded,
        Action onEc2InstanceTypeDoesNotExist,
        Action<string> otherwise)
    {
        if (this == AutoScalingGroupNotFound) onAutoScalingGroupNotFound();
        else if (this == AutoScalingGroupInvalidConfiguration) onAutoScalingGroupInvalidConfiguration();
        else if (this == Ec2SecurityGroupNotFound) onEc2SecurityGroupNotFound();
        else if (this == Ec2SecurityGroupDeletionFailure) onEc2SecurityGroupDeletionFailure();
        else if (this == Ec2LaunchTemplateNotFound) onEc2LaunchTemplateNotFound();
        else if (this == Ec2LaunchTemplateVersionMismatch) onEc2LaunchTemplateVersionMismatch();
        else if (this == Ec2SubnetNotFound) onEc2SubnetNotFound();
        else if (this == Ec2SubnetInvalidConfiguration) onEc2SubnetInvalidConfiguration();
        else if (this == IamInstanceProfileNotFound) onIamInstanceProfileNotFound();
        else if (this == Ec2SubnetMissingIpv6Assignment) onEc2SubnetMissingIpv6Assignment();
        else if (this == IamLimitExceeded) onIamLimitExceeded();
        else if (this == IamNodeRoleNotFound) onIamNodeRoleNotFound();
        else if (this == NodeCreationFailure) onNodeCreationFailure();
        else if (this == AsgInstanceLaunchFailures) onAsgInstanceLaunchFailures();
        else if (this == InstanceLimitExceeded) onInstanceLimitExceeded();
        else if (this == InsufficientFreeAddresses) onInsufficientFreeAddresses();
        else if (this == AccessDenied) onAccessDenied();
        else if (this == InternalFailure) onInternalFailure();
        else if (this == ClusterUnreachable) onClusterUnreachable();
        else if (this == AmiIdNotFound) onAmiIdNotFound();
        else if (this == AutoScalingGroupOptInRequired) onAutoScalingGroupOptInRequired();
        else if (this == AutoScalingGroupRateLimitExceeded) onAutoScalingGroupRateLimitExceeded();
        else if (this == Ec2LaunchTemplateDeletionFailure) onEc2LaunchTemplateDeletionFailure();
        else if (this == Ec2LaunchTemplateInvalidConfiguration) onEc2LaunchTemplateInvalidConfiguration();
        else if (this == Ec2LaunchTemplateMaxLimitExceeded) onEc2LaunchTemplateMaxLimitExceeded();
        else if (this == Ec2SubnetListTooLong) onEc2SubnetListTooLong();
        else if (this == IamThrottling) onIamThrottling();
        else if (this == NodeTerminationFailure) onNodeTerminationFailure();
        else if (this == PodEvictionFailure) onPodEvictionFailure();
        else if (this == SourceEc2LaunchTemplateNotFound) onSourceEc2LaunchTemplateNotFound();
        else if (this == LimitExceeded) onLimitExceeded();
        else if (this == Unknown) onUnknown();
        else if (this == AutoScalingGroupInstanceRefreshActive) onAutoScalingGroupInstanceRefreshActive();
        else if (this == KubernetesLabelInvalid) onKubernetesLabelInvalid();
        else if (this == Ec2LaunchTemplateVersionMaxLimitExceeded) onEc2LaunchTemplateVersionMaxLimitExceeded();
        else if (this == Ec2InstanceTypeDoesNotExist) onEc2InstanceTypeDoesNotExist();
        else otherwise(Value);
    }
}
