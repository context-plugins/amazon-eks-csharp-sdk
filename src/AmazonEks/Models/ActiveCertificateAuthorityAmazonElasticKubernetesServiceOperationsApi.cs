using System.Text.Json.Serialization;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record ActiveCertificateAuthorityAmazonElasticKubernetesServiceOperationsApi
{
    /// <summary>
    /// The unique identifier of the certificate authority that is currently signing certificates for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The entity that activated the current signing certificate authority, either CUSTOMER or EKS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activatedBy")]
    public ActivatedByActiveCertificateAuthority? ActivatedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
