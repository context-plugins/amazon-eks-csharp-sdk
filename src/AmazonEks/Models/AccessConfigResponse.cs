using System.Text.Json.Serialization;
using AmazonEks.Core.Models;
using AmazonEks.Models.Enums;

namespace AmazonEks.Models;

public record AccessConfigResponse
{
    /// <summary>
    /// Specifies whether or not the cluster creator IAM principal was set as a cluster admin access entry during cluster creation time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bootstrapClusterCreatorAdminPermissions")]
    public bool? BootstrapClusterCreatorAdminPermissions { get; init; }

    /// <summary>
    /// The current authentication mode of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authenticationMode")]
    public AuthenticationMode? AuthenticationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
