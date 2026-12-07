using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record ClientStat
{
    /// <summary>
    /// The user agent of the Kubernetes client using the deprecated resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userAgent")]
    public string? UserAgent { get; init; }

    /// <summary>
    /// The number of requests from the Kubernetes client seen over the last 30 days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfRequestsLast30Days")]
    public int? NumberOfRequestsLast30Days { get; init; }

    /// <summary>
    /// The timestamp of the last request seen from the Kubernetes client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRequestTime")]
    public DateTimeOffset? LastRequestTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
