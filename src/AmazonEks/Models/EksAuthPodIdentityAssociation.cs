using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record EksAuthPodIdentityAssociation
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the EKS Pod Identity association.
    /// </summary>
    [JsonPropertyName("associationArn")]
    public required string AssociationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the association.
    /// </summary>
    [JsonPropertyName("associationId")]
    public required string AssociationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
