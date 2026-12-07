using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The type of capability. Valid values are ACK, ARGOCD, or KRO.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAck>))]
public sealed class TypeAck : OpenStringEnum<TypeAck>
{
    private TypeAck(string value) : base(value)
    {
    }

    public static readonly TypeAck Ack = new("ACK");

    public static readonly TypeAck Kro = new("KRO");

    public static readonly TypeAck Argocd = new("ARGOCD");

    public TResult Match<TResult>(Func<TResult> onAck,
        Func<TResult> onKro,
        Func<TResult> onArgocd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ack => onAck(),
            _ when this == Kro => onKro(),
            _ when this == Argocd => onArgocd(),
            _ => otherwise(Value)
        };

    public void Match(Action onAck, Action onKro, Action onArgocd, Action<string> otherwise)
    {
        if (this == Ack) onAck();
        else if (this == Kro) onKro();
        else if (this == Argocd) onArgocd();
        else otherwise(Value);
    }
}
