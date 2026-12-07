using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record Credentials
{
    /// <summary>
    /// The token that applications inside the pods must pass to any service API to use the temporary credentials.
    /// </summary>
    [JsonPropertyName("sessionToken")]
    public required string SessionToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The secret access key that applications inside the pods use to sign requests.
    /// </summary>
    [JsonPropertyName("secretAccessKey")]
    public required string SecretAccessKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The access key ID that identifies the temporary security credentials.
    /// </summary>
    [JsonPropertyName("accessKeyId")]
    public required string AccessKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Unix epoch timestamp in seconds when the current credentials expire.
    /// </summary>
    [JsonPropertyName("expiration")]
    public required string Expiration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
