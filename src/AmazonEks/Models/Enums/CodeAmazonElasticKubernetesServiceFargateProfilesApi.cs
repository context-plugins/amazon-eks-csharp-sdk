using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// A brief description of the error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticKubernetesServiceFargateProfilesApi>))]
public sealed class CodeAmazonElasticKubernetesServiceFargateProfilesApi : OpenStringEnum<CodeAmazonElasticKubernetesServiceFargateProfilesApi>
{
    private CodeAmazonElasticKubernetesServiceFargateProfilesApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticKubernetesServiceFargateProfilesApi PodExecutionRoleAlreadyInUse = new(
        "PodExecutionRoleAlreadyInUse");

    public static readonly CodeAmazonElasticKubernetesServiceFargateProfilesApi AccessDenied = new("AccessDenied");

    public static readonly CodeAmazonElasticKubernetesServiceFargateProfilesApi ClusterUnreachable = new(
        "ClusterUnreachable");

    public static readonly CodeAmazonElasticKubernetesServiceFargateProfilesApi InternalFailure = new(
        "InternalFailure");

    public TResult Match<TResult>(Func<TResult> onPodExecutionRoleAlreadyInUse,
        Func<TResult> onAccessDenied,
        Func<TResult> onClusterUnreachable,
        Func<TResult> onInternalFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PodExecutionRoleAlreadyInUse => onPodExecutionRoleAlreadyInUse(),
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == ClusterUnreachable => onClusterUnreachable(),
            _ when this == InternalFailure => onInternalFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onPodExecutionRoleAlreadyInUse,
        Action onAccessDenied,
        Action onClusterUnreachable,
        Action onInternalFailure,
        Action<string> otherwise)
    {
        if (this == PodExecutionRoleAlreadyInUse) onPodExecutionRoleAlreadyInUse();
        else if (this == AccessDenied) onAccessDenied();
        else if (this == ClusterUnreachable) onClusterUnreachable();
        else if (this == InternalFailure) onInternalFailure();
        else otherwise(Value);
    }
}
