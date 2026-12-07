using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record OidcIdentityProviderConfig
{
    /// <summary>
    /// The name of the configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identityProviderConfigName")]
    public string? IdentityProviderConfigName { get; init; }

    /// <summary>
    /// The ARN of the configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identityProviderConfigArn")]
    public string? IdentityProviderConfigArn { get; init; }

    /// <summary>
    /// The name of your cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterName")]
    public string? ClusterName { get; init; }

    /// <summary>
    /// The URL of the OIDC identity provider that allows the API server to discover public signing keys for verifying tokens.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerUrl")]
    public string? IssuerUrl { get; init; }

    /// <summary>
    /// This is also known as audience. The ID of the client application that makes authentication requests to the OIDC identity provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The JSON Web token (JWT) claim that is used as the username.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usernameClaim")]
    public string? UsernameClaim { get; init; }

    /// <summary>
    /// The prefix that is prepended to username claims to prevent clashes with existing names. The prefix can't contain system:
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usernamePrefix")]
    public string? UsernamePrefix { get; init; }

    /// <summary>
    /// The JSON web token (JWT) claim that the provider uses to return your groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupsClaim")]
    public string? GroupsClaim { get; init; }

    /// <summary>
    /// The prefix that is prepended to group claims to prevent clashes with existing names (such as system: groups). For example, the value oidc: creates group names like oidc:engineering and oidc:infra. The prefix can't contain system:
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupsPrefix")]
    public string? GroupsPrefix { get; init; }

    /// <summary>
    /// The key-value pairs that describe required claims in the identity token. If set, each claim is verified to be present in the token with a matching value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiredClaims")]
    public IReadOnlyDictionary<string, string>? RequiredClaims
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Metadata that assists with categorization and organization. Each tag consists of a key and an optional value. You define both. Tags don't propagate to any other cluster or Amazon Web Services resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The status of the OIDC identity provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusOidcIdentityProviderConfig? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OidcIdentityProviderConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdentityProviderConfigName.ValueEquals(other.IdentityProviderConfigName)
            && IdentityProviderConfigArn.ValueEquals(other.IdentityProviderConfigArn)
            && ClusterName.ValueEquals(other.ClusterName)
            && IssuerUrl.ValueEquals(other.IssuerUrl)
            && ClientId.ValueEquals(other.ClientId)
            && UsernameClaim.ValueEquals(other.UsernameClaim)
            && UsernamePrefix.ValueEquals(other.UsernamePrefix)
            && GroupsClaim.ValueEquals(other.GroupsClaim)
            && GroupsPrefix.ValueEquals(other.GroupsPrefix)
            && RequiredClaims.ValueEquals(other.RequiredClaims)
            && Tags.ValueEquals(other.Tags)
            && Status.ValueEquals(other.Status)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdentityProviderConfigName);
        hash.AddValue(IdentityProviderConfigArn);
        hash.AddValue(ClusterName);
        hash.AddValue(IssuerUrl);
        hash.AddValue(ClientId);
        hash.AddValue(UsernameClaim);
        hash.AddValue(UsernamePrefix);
        hash.AddValue(GroupsClaim);
        hash.AddValue(GroupsPrefix);
        hash.AddValue(RequiredClaims);
        hash.AddValue(Tags);
        hash.AddValue(Status);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
