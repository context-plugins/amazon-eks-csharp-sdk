using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The capacity type of your managed node group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapacityType>))]
public sealed class CapacityType : OpenStringEnum<CapacityType>
{
    private CapacityType(string value) : base(value)
    {
    }

    public static readonly CapacityType OnDemand = new("ON_DEMAND");

    public static readonly CapacityType Spot = new("SPOT");

    public static readonly CapacityType CapacityBlock = new("CAPACITY_BLOCK");

    public TResult Match<TResult>(Func<TResult> onOnDemand,
        Func<TResult> onSpot,
        Func<TResult> onCapacityBlock,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemand => onOnDemand(),
            _ when this == Spot => onSpot(),
            _ when this == CapacityBlock => onCapacityBlock(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemand, Action onSpot, Action onCapacityBlock, Action<string> otherwise)
    {
        if (this == OnDemand) onOnDemand();
        else if (this == Spot) onSpot();
        else if (this == CapacityBlock) onCapacityBlock();
        else otherwise(Value);
    }
}
