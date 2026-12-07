using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The spread level used with the placement group for etcd instances on your local Amazon EKS cluster on Amazon Web Services Outposts.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpreadLevelEtcdPlacementResponse>))]
public sealed class SpreadLevelEtcdPlacementResponse : OpenStringEnum<SpreadLevelEtcdPlacementResponse>
{
    private SpreadLevelEtcdPlacementResponse(string value) : base(value)
    {
    }

    public static readonly SpreadLevelEtcdPlacementResponse Host = new("host");

    public static readonly SpreadLevelEtcdPlacementResponse Rack = new("rack");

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
