using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The entity that created the certificate authority. Certificate authorities that you create are CUSTOMER; those that Amazon EKS provisions on your behalf, such as a cluster's initial certificate authority, are EKS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CreatedBy>))]
public sealed class CreatedBy : OpenStringEnum<CreatedBy>
{
    private CreatedBy(string value) : base(value)
    {
    }

    public static readonly CreatedBy Eks = new("EKS");

    public static readonly CreatedBy Customer = new("CUSTOMER");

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
