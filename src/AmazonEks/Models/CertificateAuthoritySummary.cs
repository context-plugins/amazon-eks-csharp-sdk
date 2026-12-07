using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record CertificateAuthoritySummary
{
    /// <summary>
    /// The unique identifier of the certificate authority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The Unix epoch timestamp in seconds for when the certificate authority was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The entity that created the certificate authority, either CUSTOMER or EKS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public CreatedByCertificateAuthoritySummary? CreatedBy { get; init; }

    /// <summary>
    /// The Unix epoch timestamp in seconds for when the certificate authority was last activated. This value is absent if the certificate authority has never been activated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activatedAt")]
    public DateTimeOffset? ActivatedAt { get; init; }

    /// <summary>
    /// The entity that most recently activated the certificate authority, either CUSTOMER or EKS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activatedBy")]
    public ActivatedByCertificateAuthoritySummary? ActivatedBy { get; init; }

    /// <summary>
    /// The signing status of the certificate authority: IN_USE, ACTIVATING, or NOT_USED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signingStatus")]
    public SigningStatusCertificateAuthoritySummary? SigningStatus { get; init; }

    /// <summary>
    /// The distribution status of the certificate authority: IN_PROGRESS, COMPLETE, FAILED, or DELETING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("distributionStatus")]
    public DistributionStatusCertificateAuthoritySummary? DistributionStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
