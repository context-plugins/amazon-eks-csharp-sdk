using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The term unit of the subscription. Valid value is MONTHS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Unit>))]
public sealed class Unit : OpenStringEnum<Unit>
{
    private Unit(string value) : base(value)
    {
    }

    public static readonly Unit Months = new("MONTHS");

    public TResult Match<TResult>(Func<TResult> onMonths, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Months => onMonths(),
            _ => otherwise(Value)
        };

    public void Match(Action onMonths, Action<string> otherwise)
    {
        if (this == Months) onMonths();
        else otherwise(Value);
    }
}
