using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The error code of the issue.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticKubernetesServiceClustersApi>))]
public sealed class CodeAmazonElasticKubernetesServiceClustersApi : OpenStringEnum<CodeAmazonElasticKubernetesServiceClustersApi>
{
    private CodeAmazonElasticKubernetesServiceClustersApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi AccessDenied = new("AccessDenied");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi ClusterUnreachable = new("ClusterUnreachable");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi ConfigurationConflict = new(
        "ConfigurationConflict");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi InternalFailure = new("InternalFailure");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi ResourceLimitExceeded = new(
        "ResourceLimitExceeded");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi ResourceNotFound = new("ResourceNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi IamRoleNotFound = new("IamRoleNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi VpcNotFound = new("VpcNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi InsufficientFreeAddresses = new(
        "InsufficientFreeAddresses");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi Ec2ServiceNotSubscribed = new(
        "Ec2ServiceNotSubscribed");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi Ec2SubnetNotFound = new("Ec2SubnetNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi Ec2SecurityGroupNotFound = new(
        "Ec2SecurityGroupNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi KmsGrantRevoked = new("KmsGrantRevoked");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi KmsKeyNotFound = new("KmsKeyNotFound");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi KmsKeyMarkedForDeletion = new(
        "KmsKeyMarkedForDeletion");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi KmsKeyDisabled = new("KmsKeyDisabled");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi StsRegionalEndpointDisabled = new(
        "StsRegionalEndpointDisabled");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi UnsupportedVersion = new("UnsupportedVersion");

    public static readonly CodeAmazonElasticKubernetesServiceClustersApi Other = new("Other");

    public TResult Match<TResult>(Func<TResult> onAccessDenied,
        Func<TResult> onClusterUnreachable,
        Func<TResult> onConfigurationConflict,
        Func<TResult> onInternalFailure,
        Func<TResult> onResourceLimitExceeded,
        Func<TResult> onResourceNotFound,
        Func<TResult> onIamRoleNotFound,
        Func<TResult> onVpcNotFound,
        Func<TResult> onInsufficientFreeAddresses,
        Func<TResult> onEc2ServiceNotSubscribed,
        Func<TResult> onEc2SubnetNotFound,
        Func<TResult> onEc2SecurityGroupNotFound,
        Func<TResult> onKmsGrantRevoked,
        Func<TResult> onKmsKeyNotFound,
        Func<TResult> onKmsKeyMarkedForDeletion,
        Func<TResult> onKmsKeyDisabled,
        Func<TResult> onStsRegionalEndpointDisabled,
        Func<TResult> onUnsupportedVersion,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == ClusterUnreachable => onClusterUnreachable(),
            _ when this == ConfigurationConflict => onConfigurationConflict(),
            _ when this == InternalFailure => onInternalFailure(),
            _ when this == ResourceLimitExceeded => onResourceLimitExceeded(),
            _ when this == ResourceNotFound => onResourceNotFound(),
            _ when this == IamRoleNotFound => onIamRoleNotFound(),
            _ when this == VpcNotFound => onVpcNotFound(),
            _ when this == InsufficientFreeAddresses => onInsufficientFreeAddresses(),
            _ when this == Ec2ServiceNotSubscribed => onEc2ServiceNotSubscribed(),
            _ when this == Ec2SubnetNotFound => onEc2SubnetNotFound(),
            _ when this == Ec2SecurityGroupNotFound => onEc2SecurityGroupNotFound(),
            _ when this == KmsGrantRevoked => onKmsGrantRevoked(),
            _ when this == KmsKeyNotFound => onKmsKeyNotFound(),
            _ when this == KmsKeyMarkedForDeletion => onKmsKeyMarkedForDeletion(),
            _ when this == KmsKeyDisabled => onKmsKeyDisabled(),
            _ when this == StsRegionalEndpointDisabled => onStsRegionalEndpointDisabled(),
            _ when this == UnsupportedVersion => onUnsupportedVersion(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccessDenied,
        Action onClusterUnreachable,
        Action onConfigurationConflict,
        Action onInternalFailure,
        Action onResourceLimitExceeded,
        Action onResourceNotFound,
        Action onIamRoleNotFound,
        Action onVpcNotFound,
        Action onInsufficientFreeAddresses,
        Action onEc2ServiceNotSubscribed,
        Action onEc2SubnetNotFound,
        Action onEc2SecurityGroupNotFound,
        Action onKmsGrantRevoked,
        Action onKmsKeyNotFound,
        Action onKmsKeyMarkedForDeletion,
        Action onKmsKeyDisabled,
        Action onStsRegionalEndpointDisabled,
        Action onUnsupportedVersion,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == AccessDenied) onAccessDenied();
        else if (this == ClusterUnreachable) onClusterUnreachable();
        else if (this == ConfigurationConflict) onConfigurationConflict();
        else if (this == InternalFailure) onInternalFailure();
        else if (this == ResourceLimitExceeded) onResourceLimitExceeded();
        else if (this == ResourceNotFound) onResourceNotFound();
        else if (this == IamRoleNotFound) onIamRoleNotFound();
        else if (this == VpcNotFound) onVpcNotFound();
        else if (this == InsufficientFreeAddresses) onInsufficientFreeAddresses();
        else if (this == Ec2ServiceNotSubscribed) onEc2ServiceNotSubscribed();
        else if (this == Ec2SubnetNotFound) onEc2SubnetNotFound();
        else if (this == Ec2SecurityGroupNotFound) onEc2SecurityGroupNotFound();
        else if (this == KmsGrantRevoked) onKmsGrantRevoked();
        else if (this == KmsKeyNotFound) onKmsKeyNotFound();
        else if (this == KmsKeyMarkedForDeletion) onKmsKeyMarkedForDeletion();
        else if (this == KmsKeyDisabled) onKmsKeyDisabled();
        else if (this == StsRegionalEndpointDisabled) onStsRegionalEndpointDisabled();
        else if (this == UnsupportedVersion) onUnsupportedVersion();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
