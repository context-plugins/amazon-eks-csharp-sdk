using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The delete propagation policy for the capability. Currently, the only supported value is RETAIN, which keeps all resources managed by the capability when the capability is deleted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeletePropagationPolicy>))]
public sealed class DeletePropagationPolicy : OpenStringEnum<DeletePropagationPolicy>
{
    private DeletePropagationPolicy(string value) : base(value)
    {
    }

    public static readonly DeletePropagationPolicy Retain = new("RETAIN");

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
