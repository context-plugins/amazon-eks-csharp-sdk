using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record ClustersIdentityProviderConfigsDescribeRequest
{
    [JsonPropertyName("identityProviderConfig")]
    public required IdentityProviderConfig IdentityProviderConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
