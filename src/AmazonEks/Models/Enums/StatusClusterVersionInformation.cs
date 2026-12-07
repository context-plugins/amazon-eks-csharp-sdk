using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// This field is deprecated. Use versionStatus instead, as that field matches for input and output of this action. Current status of this cluster version.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusClusterVersionInformation>))]
public sealed class StatusClusterVersionInformation : OpenStringEnum<StatusClusterVersionInformation>
{
    private StatusClusterVersionInformation(string value) : base(value)
    {
    }

    public static readonly StatusClusterVersionInformation Unsupported = new("unsupported");

    public static readonly StatusClusterVersionInformation StandardSupport = new("standard-support");

    public static readonly StatusClusterVersionInformation ExtendedSupport = new("extended-support");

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
