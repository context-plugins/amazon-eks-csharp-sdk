using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The entity that most recently activated the certificate authority. A value of EKS indicates that Amazon EKS activated it automatically; CUSTOMER indicates that you activated it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActivatedBy>))]
public sealed class ActivatedBy : OpenStringEnum<ActivatedBy>
{
    private ActivatedBy(string value) : base(value)
    {
    }

    public static readonly ActivatedBy Eks = new("EKS");

    public static readonly ActivatedBy Customer = new("CUSTOMER");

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
