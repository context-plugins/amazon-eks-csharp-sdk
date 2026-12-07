using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record SsoIdentity
{
    /// <summary>
    /// The unique identifier of the IAM Identity CenterIAM; Identity Center user or group.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of identity. Valid values are SSO_USER or SSO_GROUP.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeAmazonElasticKubernetesServiceCapabilitiesApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
