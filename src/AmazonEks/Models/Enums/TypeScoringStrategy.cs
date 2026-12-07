using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The scoring strategy type. Valid values are LeastAllocated or MostAllocated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeScoringStrategy>))]
public sealed class TypeScoringStrategy : OpenStringEnum<TypeScoringStrategy>
{
    private TypeScoringStrategy(string value) : base(value)
    {
    }

    public static readonly TypeScoringStrategy LeastAllocated = new("LeastAllocated");

    public static readonly TypeScoringStrategy MostAllocated = new("MostAllocated");

    public TResult Match<TResult>(Func<TResult> onLeastAllocated,
        Func<TResult> onMostAllocated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LeastAllocated => onLeastAllocated(),
            _ when this == MostAllocated => onMostAllocated(),
            _ => otherwise(Value)
        };

    public void Match(Action onLeastAllocated, Action onMostAllocated, Action<string> otherwise)
    {
        if (this == LeastAllocated) onLeastAllocated();
        else if (this == MostAllocated) onMostAllocated();
        else otherwise(Value);
    }
}
