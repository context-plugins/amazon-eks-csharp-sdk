using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The signing status of the certificate authority. IN_USE means the certificate authority is currently signing certificates for the cluster, ACTIVATING means it's being promoted to the signer, and NOT_USED means it's trusted by the cluster (for example, a successor CA during a rotation, or a retired outgoing CA) but isn't the signer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SigningStatus>))]
public sealed class SigningStatus : OpenStringEnum<SigningStatus>
{
    private SigningStatus(string value) : base(value)
    {
    }

    public static readonly SigningStatus NotUsed = new("NOT_USED");

    public static readonly SigningStatus Activating = new("ACTIVATING");

    public static readonly SigningStatus InUse = new("IN_USE");

    public TResult Match<TResult>(Func<TResult> onNotUsed,
        Func<TResult> onActivating,
        Func<TResult> onInUse,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotUsed => onNotUsed(),
            _ when this == Activating => onActivating(),
            _ when this == InUse => onInUse(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotUsed, Action onActivating, Action onInUse, Action<string> otherwise)
    {
        if (this == NotUsed) onNotUsed();
        else if (this == Activating) onActivating();
        else if (this == InUse) onInUse();
        else otherwise(Value);
    }
}
