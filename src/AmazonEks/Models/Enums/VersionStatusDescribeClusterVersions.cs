using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VersionStatusDescribeClusterVersions>))]
public sealed class VersionStatusDescribeClusterVersions : OpenStringEnum<VersionStatusDescribeClusterVersions>
{
    private VersionStatusDescribeClusterVersions(string value) : base(value)
    {
    }

    public static readonly VersionStatusDescribeClusterVersions Unsupported = new("UNSUPPORTED");

    public static readonly VersionStatusDescribeClusterVersions StandardSupport = new("STANDARD_SUPPORT");

    public static readonly VersionStatusDescribeClusterVersions ExtendedSupport = new("EXTENDED_SUPPORT");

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
