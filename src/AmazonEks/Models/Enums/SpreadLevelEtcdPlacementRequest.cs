using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// Optional parameter to specify the placement group spread level for etcd instances. If not provided, Amazon EKS will deploy etcd instances without a placement group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpreadLevelEtcdPlacementRequest>))]
public sealed class SpreadLevelEtcdPlacementRequest : OpenStringEnum<SpreadLevelEtcdPlacementRequest>
{
    private SpreadLevelEtcdPlacementRequest(string value) : base(value)
    {
    }

    public static readonly SpreadLevelEtcdPlacementRequest Host = new("host");

    public static readonly SpreadLevelEtcdPlacementRequest Rack = new("rack");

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
