using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusDescribeClusterVersions>))]
public sealed class StatusDescribeClusterVersions : OpenStringEnum<StatusDescribeClusterVersions>
{
    private StatusDescribeClusterVersions(string value) : base(value)
    {
    }

    public static readonly StatusDescribeClusterVersions Unsupported = new("unsupported");

    public static readonly StatusDescribeClusterVersions StandardSupport = new("standard-support");

    public static readonly StatusDescribeClusterVersions ExtendedSupport = new("extended-support");

    public TResult Match<TResult>(Func<TResult> onUnsupported,
        Func<TResult> onStandardSupport,
        Func<TResult> onExtendedSupport,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unsupported => onUnsupported(),
            _ when this == StandardSupport => onStandardSupport(),
            _ when this == ExtendedSupport => onExtendedSupport(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnsupported,
        Action onStandardSupport,
        Action onExtendedSupport,
        Action<string> otherwise)
    {
        if (this == Unsupported) onUnsupported();
        else if (this == StandardSupport) onStandardSupport();
        else if (this == ExtendedSupport) onExtendedSupport();
        else otherwise(Value);
    }
}
