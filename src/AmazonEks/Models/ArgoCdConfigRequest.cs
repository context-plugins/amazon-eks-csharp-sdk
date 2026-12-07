using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record ArgoCdConfigRequest
{
    /// <summary>
    /// The Kubernetes namespace where Argo CD resources will be created. If not specified, the default namespace is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    [JsonPropertyName("awsIdc")]
    public required ArgoCdAwsIdcConfigRequest AwsIdc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of role mappings that define which IAM Identity CenterIAM; Identity Center users or groups have which Argo CD roles. Each mapping associates an Argo CD role (ADMIN, EDITOR, or VIEWER) with one or more IAM Identity CenterIAM; Identity Center identities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rbacRoleMappings")]
    public IReadOnlyList<ArgoCdRoleMapping>? RbacRoleMappings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkAccess")]
    public ArgoCdNetworkAccessConfigRequest? NetworkAccess { get; init; }

    /// <summary>
    /// An optional prefix used to construct the hostname of the Argo CD server endpoint. If not specified, Amazon EKS automatically generates the endpoint. This value can't be changed after the capability is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endpointPrefix")]
    public string? EndpointPrefix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ArgoCdConfigRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Namespace.ValueEquals(other.Namespace)
            && AwsIdc.ValueEquals(other.AwsIdc)
            && RbacRoleMappings.ValueEquals(other.RbacRoleMappings)
            && NetworkAccess.ValueEquals(other.NetworkAccess)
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
        hash.AddValue(EndpointPrefix);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
