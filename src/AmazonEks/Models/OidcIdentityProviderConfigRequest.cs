using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record OidcIdentityProviderConfigRequest
{
    /// <summary>
    /// The name of the OIDC provider configuration.
    /// </summary>
    [JsonPropertyName("identityProviderConfigName")]
    public required string IdentityProviderConfigName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL of the OIDC identity provider that allows the API server to discover public signing keys for verifying tokens. The URL must begin with https:// and should correspond to the iss claim in the provider's OIDC ID tokens. Based on the OIDC standard, path components are allowed but query parameters are not. Typically the URL consists of only a hostname, like https://server.example.org or https://example.com. This URL should point to the level below .well-known/openid-configuration and must be publicly accessible over the internet.
    /// </summary>
    [JsonPropertyName("issuerUrl")]
    public required string IssuerUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This is also known as audience. The ID for the client application that makes authentication requests to the OIDC identity provider.
    /// </summary>
    [JsonPropertyName("clientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON Web Token (JWT) claim to use as the username. The default is sub, which is expected to be a unique identifier of the end user. You can choose other claims, such as email or name, depending on the OIDC identity provider. Claims other than email are prefixed with the issuer URL to prevent naming clashes with other plug-ins.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usernameClaim")]
    public string? UsernameClaim { get; init; }

    /// <summary>
    /// The prefix that is prepended to username claims to prevent clashes with existing names. If you do not provide this field, and username is a value other than email, the prefix defaults to issuerurl#. You can use the value - to disable all prefixing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usernamePrefix")]
    public string? UsernamePrefix { get; init; }

    /// <summary>
    /// The JWT claim that the provider uses to return your groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupsClaim")]
    public string? GroupsClaim { get; init; }

    /// <summary>
    /// The prefix that is prepended to group claims to prevent clashes with existing names (such as system: groups). For example, the value oidc: will create group names like oidc:engineering and oidc:infra.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupsPrefix")]
    public string? GroupsPrefix { get; init; }

    /// <summary>
    /// The key value pairs that describe required claims in the identity token. If set, each claim is verified to be present in the token with a matching value. For the maximum number of claims that you can require, see Amazon EKS service quotas in the Amazon EKS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiredClaims")]
    public IReadOnlyDictionary<string, string>? RequiredClaims
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OidcIdentityProviderConfigRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdentityProviderConfigName.ValueEquals(other.IdentityProviderConfigName)
            && IssuerUrl.ValueEquals(other.IssuerUrl)
            && ClientId.ValueEquals(other.ClientId)
            && UsernameClaim.ValueEquals(other.UsernameClaim)
            && UsernamePrefix.ValueEquals(other.UsernamePrefix)
            && GroupsClaim.ValueEquals(other.GroupsClaim)
            && GroupsPrefix.ValueEquals(other.GroupsPrefix)
            && RequiredClaims.ValueEquals(other.RequiredClaims)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdentityProviderConfigName);
        hash.AddValue(IssuerUrl);
        hash.AddValue(ClientId);
        hash.AddValue(UsernameClaim);
        hash.AddValue(UsernamePrefix);
        hash.AddValue(GroupsClaim);
        hash.AddValue(GroupsPrefix);
        hash.AddValue(RequiredClaims);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
