using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record ClustersAddonsRequest
{
    /// <summary>
    /// The name of the add-on. The name must match one of the names returned by DescribeAddonVersions.
    /// </summary>
    [JsonPropertyName("addonName")]
    public required string AddonName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// How to resolve field value conflicts for an Amazon EKS add-on. Conflicts are handled based on the value you choose: None – If the self-managed version of the add-on is installed on your cluster, Amazon EKS doesn't change the value. Creation of the add-on might fail. Overwrite – If the self-managed version of the add-on is installed on your cluster and the Amazon EKS default value is different than the existing value, Amazon EKS changes the value to the Amazon EKS default value. Preserve – This is similar to the NONE option. If the self-managed version of the add-on is installed on your cluster
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolveConflicts")]
    public ResolveConflicts? ResolveConflicts { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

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
    /// The set of configuration values for the add-on that's created. The values that you provide are validated against the schema returned by DescribeAddonConfiguration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationValues")]
    public string? ConfigurationValues { get; init; }

    /// <summary>
    /// An array of EKS Pod Identity associations to be created. Each association maps a Kubernetes service account to an IAM role. For more information, see Attach an IAM Role to an Amazon EKS add-on using EKS Pod Identity in the Amazon EKS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podIdentityAssociations")]
    public IReadOnlyList<AddonPodIdentityAssociations>? PodIdentityAssociations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaceConfig")]
    public AddonNamespaceConfigRequest? NamespaceConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClustersAddonsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddonName.ValueEquals(other.AddonName)
            && AddonVersion.ValueEquals(other.AddonVersion)
            && ServiceAccountRoleArn.ValueEquals(other.ServiceAccountRoleArn)
            && ResolveConflicts.ValueEquals(other.ResolveConflicts)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && Tags.ValueEquals(other.Tags)
            && ConfigurationValues.ValueEquals(other.ConfigurationValues)
            && PodIdentityAssociations.ValueEquals(other.PodIdentityAssociations)
            && NamespaceConfig.ValueEquals(other.NamespaceConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddonName);
        hash.AddValue(AddonVersion);
        hash.AddValue(ServiceAccountRoleArn);
        hash.AddValue(ResolveConflicts);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(Tags);
        hash.AddValue(ConfigurationValues);
        hash.AddValue(PodIdentityAssociations);
        hash.AddValue(NamespaceConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
