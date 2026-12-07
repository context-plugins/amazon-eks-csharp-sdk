using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The entity that created the certificate authority, either CUSTOMER or EKS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CreatedByCertificateAuthoritySummary>))]
public sealed class CreatedByCertificateAuthoritySummary : OpenStringEnum<CreatedByCertificateAuthoritySummary>
{
    private CreatedByCertificateAuthoritySummary(string value) : base(value)
    {
    }

    public static readonly CreatedByCertificateAuthoritySummary Eks = new("EKS");

    public static readonly CreatedByCertificateAuthoritySummary Customer = new("CUSTOMER");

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
