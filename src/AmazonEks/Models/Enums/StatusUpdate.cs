using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The current status of the update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdate>))]
public sealed class StatusUpdate : OpenStringEnum<StatusUpdate>
{
    private StatusUpdate(string value) : base(value)
    {
    }

    public static readonly StatusUpdate InProgress = new("InProgress");

    public static readonly StatusUpdate Failed = new("Failed");

    public static readonly StatusUpdate Cancelled = new("Cancelled");

    public static readonly StatusUpdate Successful = new("Successful");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<TResult> onSuccessful,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Successful => onSuccessful(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onFailed,
        Action onCancelled,
        Action onSuccessful,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else if (this == Successful) onSuccessful();
        else otherwise(Value);
    }
}
