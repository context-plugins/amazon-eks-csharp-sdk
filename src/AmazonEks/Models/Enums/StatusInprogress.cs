using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The current status of the insights refresh operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInprogress>))]
public sealed class StatusInprogress : OpenStringEnum<StatusInprogress>
{
    private StatusInprogress(string value) : base(value)
    {
    }

    public static readonly StatusInprogress InProgress = new("IN_PROGRESS");

    public static readonly StatusInprogress Failed = new("FAILED");

    public static readonly StatusInprogress Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onFailed, Action onCompleted, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
