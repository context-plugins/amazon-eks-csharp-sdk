using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The scope type of an access policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Cluster = new("cluster");

    public static readonly TypeEnum Namespace = new("namespace");

    public TResult Match<TResult>(Func<TResult> onCluster,
        Func<TResult> onNamespace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cluster => onCluster(),
            _ when this == Namespace => onNamespace(),
            _ => otherwise(Value)
        };

    public void Match(Action onCluster, Action onNamespace, Action<string> otherwise)
    {
        if (this == Cluster) onCluster();
        else if (this == Namespace) onNamespace();
        else otherwise(Value);
    }
}
