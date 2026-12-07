using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record AssumeRoleForPodIdentityResponse
{
    [JsonPropertyName("subject")]
    public required Subject Subject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identity that is allowed to use the credentials. This value is always pods.eks.amazonaws.com.
    /// </summary>
    [JsonPropertyName("audience")]
    public required string Audience
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("podIdentityAssociation")]
    public required EksAuthPodIdentityAssociation PodIdentityAssociation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("assumedRoleUser")]
    public required AssumedRoleUser AssumedRoleUser
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("credentials")]
    public required Credentials Credentials
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the workload identity provider for the returned credentials. Returned only for associations with workload identity enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workloadIdentityProviderArn")]
    public string? WorkloadIdentityProviderArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
