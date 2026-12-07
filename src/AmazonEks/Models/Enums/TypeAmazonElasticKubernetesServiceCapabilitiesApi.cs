using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The type of identity. Valid values are SSO_USER or SSO_GROUP.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonElasticKubernetesServiceCapabilitiesApi>))]
public sealed class TypeAmazonElasticKubernetesServiceCapabilitiesApi : OpenStringEnum<TypeAmazonElasticKubernetesServiceCapabilitiesApi>
{
    private TypeAmazonElasticKubernetesServiceCapabilitiesApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonElasticKubernetesServiceCapabilitiesApi SsoUser = new("SSO_USER");

    public static readonly TypeAmazonElasticKubernetesServiceCapabilitiesApi SsoGroup = new("SSO_GROUP");

    public TResult Match<TResult>(Func<TResult> onSsoUser, Func<TResult> onSsoGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsoUser => onSsoUser(),
            _ when this == SsoGroup => onSsoGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsoUser, Action onSsoGroup, Action<string> otherwise)
    {
        if (this == SsoUser) onSsoUser();
        else if (this == SsoGroup) onSsoGroup();
        else otherwise(Value);
    }
}
