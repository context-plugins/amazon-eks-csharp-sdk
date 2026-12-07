using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The entity that activated the current signing certificate authority, either CUSTOMER or EKS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActivatedByActiveCertificateAuthority>))]
public sealed class ActivatedByActiveCertificateAuthority : OpenStringEnum<ActivatedByActiveCertificateAuthority>
{
    private ActivatedByActiveCertificateAuthority(string value) : base(value)
    {
    }

    public static readonly ActivatedByActiveCertificateAuthority Eks = new("EKS");

    public static readonly ActivatedByActiveCertificateAuthority Customer = new("CUSTOMER");

    public TResult Match<TResult>(Func<TResult> onEks, Func<TResult> onCustomer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eks => onEks(),
            _ when this == Customer => onCustomer(),
            _ => otherwise(Value)
        };

    public void Match(Action onEks, Action onCustomer, Action<string> otherwise)
    {
        if (this == Eks) onEks();
        else if (this == Customer) onCustomer();
        else otherwise(Value);
    }
}
