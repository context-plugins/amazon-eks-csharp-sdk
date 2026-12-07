using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record ConnectorConfigResponse
{
    /// <summary>
    /// A unique ID associated with the cluster for registration purposes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activationId")]
    public string? ActivationId { get; init; }

    /// <summary>
    /// A unique code associated with the cluster for registration purposes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activationCode")]
    public string? ActivationCode { get; init; }

    /// <summary>
    /// The expiration time of the connected cluster. The cluster's YAML file must be applied through the native provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activationExpiry")]
    public DateTimeOffset? ActivationExpiry { get; init; }

    /// <summary>
    /// The cluster's cloud service provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provider")]
    public string? Provider { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the role to communicate with services from the connected Kubernetes cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
