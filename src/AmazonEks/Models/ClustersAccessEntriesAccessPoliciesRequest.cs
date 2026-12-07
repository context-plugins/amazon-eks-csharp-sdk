using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record ClustersAccessEntriesAccessPoliciesRequest
{
    /// <summary>
    /// The ARN of the AccessPolicy that you're associating. For a list of ARNs, use ListAccessPolicies.
    /// </summary>
    [JsonPropertyName("policyArn")]
    public required string PolicyArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("accessScope")]
    public required AccessScope AccessScope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
