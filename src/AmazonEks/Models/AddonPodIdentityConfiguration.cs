using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record AddonPodIdentityConfiguration
{
    /// <summary>
    /// The Kubernetes Service Account name used by the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAccount")]
    public string? ServiceAccount { get; init; }

    /// <summary>
    /// A suggested IAM Policy for the add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedManagedPolicies")]
    public IReadOnlyList<string>? RecommendedManagedPolicies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddonPodIdentityConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceAccount.ValueEquals(other.ServiceAccount)
            && RecommendedManagedPolicies.ValueEquals(other.RecommendedManagedPolicies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceAccount);
        hash.AddValue(RecommendedManagedPolicies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
