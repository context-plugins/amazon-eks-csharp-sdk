using System.Text.Json.Serialization;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record CapabilityIssue
{
    /// <summary>
    /// A code identifying the type of issue. This can be used to programmatically handle specific issue types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("code")]
    public CodeAmazonElasticKubernetesServiceCapabilitiesApi? Code { get; init; }

    /// <summary>
    /// A human-readable message describing the issue and potential remediation steps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
