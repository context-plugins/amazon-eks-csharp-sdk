using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// A code identifying the type of issue. This can be used to programmatically handle specific issue types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticKubernetesServiceCapabilitiesApi>))]
public sealed class CodeAmazonElasticKubernetesServiceCapabilitiesApi : OpenStringEnum<CodeAmazonElasticKubernetesServiceCapabilitiesApi>
{
    private CodeAmazonElasticKubernetesServiceCapabilitiesApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticKubernetesServiceCapabilitiesApi AccessDenied = new("AccessDenied");

    public static readonly CodeAmazonElasticKubernetesServiceCapabilitiesApi ClusterUnreachable = new(
        "ClusterUnreachable");

    public TResult Match<TResult>(Func<TResult> onAccessDenied,
        Func<TResult> onClusterUnreachable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == ClusterUnreachable => onClusterUnreachable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccessDenied, Action onClusterUnreachable, Action<string> otherwise)
    {
        if (this == AccessDenied) onAccessDenied();
        else if (this == ClusterUnreachable) onClusterUnreachable();
        else otherwise(Value);
    }
}
