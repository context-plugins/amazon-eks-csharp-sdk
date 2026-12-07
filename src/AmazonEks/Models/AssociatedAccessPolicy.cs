using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record AssociatedAccessPolicy
{
    /// <summary>
    /// The ARN of the AccessPolicy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyArn")]
    public string? PolicyArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessScope")]
    public AccessScope? AccessScope { get; init; }

    /// <summary>
    /// The date and time the AccessPolicy was associated with an AccessEntry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("associatedAt")]
    public DateTimeOffset? AssociatedAt { get; init; }

    /// <summary>
    /// The Unix epoch timestamp for the last modification to the object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modifiedAt")]
    public DateTimeOffset? ModifiedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
