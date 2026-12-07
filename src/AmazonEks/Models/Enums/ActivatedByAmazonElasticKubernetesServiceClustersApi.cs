using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The entity that activated the current signing certificate authority, either CUSTOMER or EKS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActivatedByAmazonElasticKubernetesServiceClustersApi>))]
public sealed class ActivatedByAmazonElasticKubernetesServiceClustersApi : OpenStringEnum<ActivatedByAmazonElasticKubernetesServiceClustersApi>
{
    private ActivatedByAmazonElasticKubernetesServiceClustersApi(string value) : base(value)
    {
    }

    public static readonly ActivatedByAmazonElasticKubernetesServiceClustersApi Eks = new("EKS");

    public static readonly ActivatedByAmazonElasticKubernetesServiceClustersApi Customer = new("CUSTOMER");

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
