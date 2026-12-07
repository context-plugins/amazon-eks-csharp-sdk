using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The updated delete propagation policy for the capability. Currently, the only supported value is RETAIN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeletePropagationPolicyClustersCapabilitiesRequest>))]
public sealed class DeletePropagationPolicyClustersCapabilitiesRequest : OpenStringEnum<DeletePropagationPolicyClustersCapabilitiesRequest>
{
    private DeletePropagationPolicyClustersCapabilitiesRequest(string value) : base(value)
    {
    }

    public static readonly DeletePropagationPolicyClustersCapabilitiesRequest Retain = new("RETAIN");

    public TResult Match<TResult>(Func<TResult> onRetain, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Retain => onRetain(),
            _ => otherwise(Value)
        };

    public void Match(Action onRetain, Action<string> otherwise)
    {
        if (this == Retain) onRetain();
        else otherwise(Value);
    }
}
