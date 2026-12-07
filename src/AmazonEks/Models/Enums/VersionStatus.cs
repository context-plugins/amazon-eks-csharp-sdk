using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// Current status of this cluster version.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VersionStatus>))]
public sealed class VersionStatus : OpenStringEnum<VersionStatus>
{
    private VersionStatus(string value) : base(value)
    {
    }

    public static readonly VersionStatus Unsupported = new("UNSUPPORTED");

    public static readonly VersionStatus StandardSupport = new("STANDARD_SUPPORT");

    public static readonly VersionStatus ExtendedSupport = new("EXTENDED_SUPPORT");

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
