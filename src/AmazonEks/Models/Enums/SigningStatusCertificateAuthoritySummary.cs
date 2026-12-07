using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The signing status of the certificate authority: IN_USE, ACTIVATING, or NOT_USED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SigningStatusCertificateAuthoritySummary>))]
public sealed class SigningStatusCertificateAuthoritySummary : OpenStringEnum<SigningStatusCertificateAuthoritySummary>
{
    private SigningStatusCertificateAuthoritySummary(string value) : base(value)
    {
    }

    public static readonly SigningStatusCertificateAuthoritySummary NotUsed = new("NOT_USED");

    public static readonly SigningStatusCertificateAuthoritySummary Activating = new("ACTIVATING");

    public static readonly SigningStatusCertificateAuthoritySummary InUse = new("IN_USE");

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
