using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record FargateProfileIssue
{
    /// <summary>
    /// A brief description of the error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("code")]
    public CodeAmazonElasticKubernetesServiceFargateProfilesApi? Code { get; init; }

    /// <summary>
    /// The error message associated with the issue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// The Amazon Web Services resources that are affected by this issue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceIds")]
    public IReadOnlyList<string>? ResourceIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FargateProfileIssue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Code.ValueEquals(other.Code)
            && Message.ValueEquals(other.Message)
            && ResourceIds.ValueEquals(other.ResourceIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Code);
        hash.AddValue(Message);
        hash.AddValue(ResourceIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
