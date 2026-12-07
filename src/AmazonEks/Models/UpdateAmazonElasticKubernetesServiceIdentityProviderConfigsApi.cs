using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record UpdateAmazonElasticKubernetesServiceIdentityProviderConfigsApi
{
    /// <summary>
    /// A UUID that is used to track the update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The current status of the update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusUpdate? Status { get; init; }

    /// <summary>
    /// The type of the update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeUpdate? Type { get; init; }

    /// <summary>
    /// A key-value map that contains the parameters associated with the update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("params")]
    public IReadOnlyList<UpdateParam>? Params { get; init; }

    /// <summary>
    /// The Unix epoch timestamp at object creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// Any errors associated with a Failed update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errors")]
    public IReadOnlyList<ErrorDetail>? Errors { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cancellation")]
    public CancellationAmazonElasticKubernetesServiceIdentityProviderConfigsApi? Cancellation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateAmazonElasticKubernetesServiceIdentityProviderConfigsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Status.ValueEquals(other.Status)
            && Type.ValueEquals(other.Type)
            && Params.ValueEquals(other.Params)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Errors.ValueEquals(other.Errors)
            && Cancellation.ValueEquals(other.Cancellation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Status);
        hash.AddValue(Type);
        hash.AddValue(Params);
        hash.AddValue(CreatedAt);
        hash.AddValue(Errors);
        hash.AddValue(Cancellation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
