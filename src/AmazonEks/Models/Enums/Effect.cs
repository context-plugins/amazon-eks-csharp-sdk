using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The effect of the taint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Effect>))]
public sealed class Effect : OpenStringEnum<Effect>
{
    private Effect(string value) : base(value)
    {
    }

    public static readonly Effect NoSchedule = new("NO_SCHEDULE");

    public static readonly Effect NoExecute = new("NO_EXECUTE");

    public static readonly Effect PreferNoSchedule = new("PREFER_NO_SCHEDULE");

    public TResult Match<TResult>(Func<TResult> onNoSchedule,
        Func<TResult> onNoExecute,
        Func<TResult> onPreferNoSchedule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoSchedule => onNoSchedule(),
            _ when this == NoExecute => onNoExecute(),
            _ when this == PreferNoSchedule => onPreferNoSchedule(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoSchedule, Action onNoExecute, Action onPreferNoSchedule, Action<string> otherwise)
    {
        if (this == NoSchedule) onNoSchedule();
        else if (this == NoExecute) onNoExecute();
        else if (this == PreferNoSchedule) onPreferNoSchedule();
        else otherwise(Value);
    }
}
