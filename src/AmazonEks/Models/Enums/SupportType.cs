using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// If the cluster is set to EXTENDED, it will enter extended support at the end of standard support. If the cluster is set to STANDARD, it will be automatically upgraded at the end of standard support. Learn more about EKS Extended Support in the Amazon EKS User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SupportType>))]
public sealed class SupportType : OpenStringEnum<SupportType>
{
    private SupportType(string value) : base(value)
    {
    }

    public static readonly SupportType Standard = new("STANDARD");

    public static readonly SupportType Extended = new("EXTENDED");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onExtended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Extended => onExtended(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onExtended, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Extended) onExtended();
        else otherwise(Value);
    }
}
