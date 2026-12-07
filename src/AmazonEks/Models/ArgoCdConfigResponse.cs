using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record ArgoCdConfigResponse
{
    /// <summary>
    /// The Kubernetes namespace where Argo CD resources are monitored by your Argo CD Capability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsIdc")]
    public ArgoCdAwsIdcConfigResponse? AwsIdc { get; init; }

    /// <summary>
    /// The list of role mappings that define which IAM Identity CenterIAM; Identity Center users or groups have which Argo CD roles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rbacRoleMappings")]
    public IReadOnlyList<ArgoCdRoleMapping>? RbacRoleMappings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkAccess")]
    public ArgoCdNetworkAccessConfigResponse? NetworkAccess { get; init; }

    /// <summary>
    /// The URL of the Argo CD server. Use this URL to access the Argo CD web interface and API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverUrl")]
    public string? ServerUrl { get; init; }

    /// <summary>
    /// The prefix that was configured for the hostname of the Argo CD server endpoint when the capability was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endpointPrefix")]
    public string? EndpointPrefix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ArgoCdConfigResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Namespace.ValueEquals(other.Namespace)
            && AwsIdc.ValueEquals(other.AwsIdc)
            && RbacRoleMappings.ValueEquals(other.RbacRoleMappings)
            && NetworkAccess.ValueEquals(other.NetworkAccess)
            && ServerUrl.ValueEquals(other.ServerUrl)
            && EndpointPrefix.ValueEquals(other.EndpointPrefix)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Namespace);
        hash.AddValue(AwsIdc);
        hash.AddValue(RbacRoleMappings);
        hash.AddValue(NetworkAccess);
        hash.AddValue(ServerUrl);
        hash.AddValue(EndpointPrefix);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
