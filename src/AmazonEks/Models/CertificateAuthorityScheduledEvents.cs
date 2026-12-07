using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record CertificateAuthorityScheduledEvents
{
    /// <summary>
    /// The earliest Unix epoch timestamp in seconds at which Amazon EKS may automatically activate this certificate authority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstAutoActivation")]
    public DateTimeOffset? FirstAutoActivation { get; init; }

    /// <summary>
    /// The Unix epoch timestamp in seconds by which Amazon EKS will automatically activate this certificate authority if you haven't already activated it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finalAutoActivation")]
    public DateTimeOffset? FinalAutoActivation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
