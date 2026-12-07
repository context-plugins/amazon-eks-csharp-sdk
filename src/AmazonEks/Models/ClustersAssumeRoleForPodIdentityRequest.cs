using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record ClustersAssumeRoleForPodIdentityRequest
{
    /// <summary>
    /// The token of the Kubernetes service account for the pod.
    /// </summary>
    [JsonPropertyName("token")]
    public required string Token
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Kubernetes node name of the worker node where the pod is running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eksNodeName")]
    public string? EksNodeName { get; init; }

    /// <summary>
    /// The Amazon EC2 instance ID of the worker node where the pod is running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The Availability Zone ID of the worker node where the pod is running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("zone")]
    public string? Zone { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
