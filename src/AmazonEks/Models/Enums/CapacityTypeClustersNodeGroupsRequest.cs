using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The capacity type for your node group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapacityTypeClustersNodeGroupsRequest>))]
public sealed class CapacityTypeClustersNodeGroupsRequest : OpenStringEnum<CapacityTypeClustersNodeGroupsRequest>
{
    private CapacityTypeClustersNodeGroupsRequest(string value) : base(value)
    {
    }

    public static readonly CapacityTypeClustersNodeGroupsRequest OnDemand = new("ON_DEMAND");

    public static readonly CapacityTypeClustersNodeGroupsRequest Spot = new("SPOT");

    public static readonly CapacityTypeClustersNodeGroupsRequest CapacityBlock = new("CAPACITY_BLOCK");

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
