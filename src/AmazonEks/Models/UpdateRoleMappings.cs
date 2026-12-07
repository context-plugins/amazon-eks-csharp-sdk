using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record UpdateRoleMappings
{
    /// <summary>
    /// A list of role mappings to add or update. If a mapping for the specified role already exists, it will be updated with the new identities. If it doesn't exist, a new mapping will be created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addOrUpdateRoleMappings")]
    public IReadOnlyList<ArgoCdRoleMapping>? AddOrUpdateRoleMappings { get; init; }

    /// <summary>
    /// A list of role mappings to remove from the RBAC configuration. Each mapping specifies an Argo CD role (ADMIN, EDITOR, or VIEWER) and the identities to remove from that role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("removeRoleMappings")]
    public IReadOnlyList<ArgoCdRoleMapping>? RemoveRoleMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateRoleMappings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddOrUpdateRoleMappings.ValueEquals(other.AddOrUpdateRoleMappings)
            && RemoveRoleMappings.ValueEquals(other.RemoveRoleMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddOrUpdateRoleMappings);
        hash.AddValue(RemoveRoleMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
