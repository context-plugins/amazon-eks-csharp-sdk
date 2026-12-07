using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// Optional parameter to specify the placement group spread level for control plane instances. If not provided, Amazon EKS will deploy control plane instances without a placement group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpreadLevelControlPlanePlacementRequest>))]
public sealed class SpreadLevelControlPlanePlacementRequest : OpenStringEnum<SpreadLevelControlPlanePlacementRequest>
{
    private SpreadLevelControlPlanePlacementRequest(string value) : base(value)
    {
    }

    public static readonly SpreadLevelControlPlanePlacementRequest Host = new("host");

    public static readonly SpreadLevelControlPlanePlacementRequest Rack = new("rack");

    public TResult Match<TResult>(Func<TResult> onHost, Func<TResult> onRack, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Host => onHost(),
            _ when this == Rack => onRack(),
            _ => otherwise(Value)
        };

    public void Match(Action onHost, Action onRack, Action<string> otherwise)
    {
        if (this == Host) onHost();
        else if (this == Rack) onRack();
        else otherwise(Value);
    }
}
