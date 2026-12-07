using System.Text.Json.Serialization;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record ArgoCdAwsIdcConfigResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM Identity CenterIAM; Identity Center instance used for authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idcInstanceArn")]
    public string? IdcInstanceArn { get; init; }

    /// <summary>
    /// The Region where the IAM Identity CenterIAM; Identity Center instance is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idcRegion")]
    public string? IdcRegion { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the managed application created in IAM Identity CenterIAM; Identity Center for this Argo CD capability. This application is automatically created and managed by Amazon EKS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idcManagedApplicationArn")]
    public string? IdcManagedApplicationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
