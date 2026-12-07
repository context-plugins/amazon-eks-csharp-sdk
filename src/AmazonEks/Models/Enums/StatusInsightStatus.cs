using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The status of the resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInsightStatus>))]
public sealed class StatusInsightStatus : OpenStringEnum<StatusInsightStatus>
{
    private StatusInsightStatus(string value) : base(value)
    {
    }

    public static readonly StatusInsightStatus Passing = new("PASSING");

    public static readonly StatusInsightStatus Warning = new("WARNING");

    public static readonly StatusInsightStatus Error = new("ERROR");

    public static readonly StatusInsightStatus Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onPassing,
        Func<TResult> onWarning,
        Func<TResult> onError,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passing => onPassing(),
            _ when this == Warning => onWarning(),
            _ when this == Error => onError(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassing, Action onWarning, Action onError, Action onUnknown, Action<string> otherwise)
    {
        if (this == Passing) onPassing();
        else if (this == Warning) onWarning();
        else if (this == Error) onError();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
