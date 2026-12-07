using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record ArgoCdRoleMapping
{
    /// <summary>
    /// The Argo CD role to assign. Valid values are: ADMIN – Full administrative access to Argo CD. EDITOR – Edit access to Argo CD resources. VIEWER – Read-only access to Argo CD resources.
    /// </summary>
    [JsonPropertyName("role")]
    public required Role Role
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of IAM Identity CenterIAM; Identity Center identities (users or groups) that should be assigned this Argo CD role.
    /// </summary>
    [JsonPropertyName("identities")]
    public required IReadOnlyList<SsoIdentity> Identities
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ArgoCdRoleMapping? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Role.ValueEquals(other.Role)
            && Identities.ValueEquals(other.Identities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Role);
        hash.AddValue(Identities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
