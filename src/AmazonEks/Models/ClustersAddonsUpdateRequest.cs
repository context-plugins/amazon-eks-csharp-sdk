using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record ClustersAddonsUpdateRequest
{
    /// <summary>
    /// The version of the add-on. The version must match one of the versions returned by DescribeAddonVersions .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonVersion")]
    public string? AddonVersion { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an existing IAM role to bind to the add-on's service account. The role must be assigned the IAM permissions required by the add-on. If you don't specify an existing IAM role, then the add-on uses the permissions assigned to the node IAM role. For more information, see Amazon EKS node IAM role in the Amazon EKS User Guide. To specify an existing IAM role, you must have an IAM OpenID Connect (OIDC) provider created for your cluster. For more information, see Enabling IAM roles for service accounts on your cluster in the Amazon EKS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAccountRoleArn")]
    public string? ServiceAccountRoleArn { get; init; }

    /// <summary>
    /// How to resolve field value conflicts for an Amazon EKS add-on if you've changed a value from the Amazon EKS default value. Conflicts are handled based on the option you choose: None – Amazon EKS doesn't change the value. The update might fail. Overwrite – Amazon EKS overwrites the changed value back to the Amazon EKS default value. Preserve – Amazon EKS preserves the value. If you choose this option, we recommend that you test any field and value changes on a non-production cluster before updating the add-on on your production cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolveConflicts")]
    public ResolveConflictsAmazonElasticKubernetesServiceOperationsApi? ResolveConflicts { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// The set of configuration values for the add-on that's created. The values that you provide are validated against the schema returned by DescribeAddonConfiguration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationValues")]
    public string? ConfigurationValues { get; init; }

    /// <summary>
    /// An array of EKS Pod Identity associations to be updated. Each association maps a Kubernetes service account to an IAM role. If this value is left blank, no change. If an empty array is provided, existing associations owned by the add-on are deleted. For more information, see Attach an IAM Role to an Amazon EKS add-on using EKS Pod Identity in the Amazon EKS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podIdentityAssociations")]
    public IReadOnlyList<AddonPodIdentityAssociations>? PodIdentityAssociations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClustersAddonsUpdateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddonVersion.ValueEquals(other.AddonVersion)
            && ServiceAccountRoleArn.ValueEquals(other.ServiceAccountRoleArn)
            && ResolveConflicts.ValueEquals(other.ResolveConflicts)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && ConfigurationValues.ValueEquals(other.ConfigurationValues)
            && PodIdentityAssociations.ValueEquals(other.PodIdentityAssociations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddonVersion);
        hash.AddValue(ServiceAccountRoleArn);
        hash.AddValue(ResolveConflicts);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(ConfigurationValues);
        hash.AddValue(PodIdentityAssociations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
