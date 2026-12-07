using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The status of the OIDC identity provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusOidcIdentityProviderConfig>))]
public sealed class StatusOidcIdentityProviderConfig : OpenStringEnum<StatusOidcIdentityProviderConfig>
{
    private StatusOidcIdentityProviderConfig(string value) : base(value)
    {
    }

    public static readonly StatusOidcIdentityProviderConfig Creating = new("CREATING");

    public static readonly StatusOidcIdentityProviderConfig Deleting = new("DELETING");

    public static readonly StatusOidcIdentityProviderConfig Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onDeleting,
        Func<TResult> onActive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating, Action onDeleting, Action onActive, Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Deleting) onDeleting();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
