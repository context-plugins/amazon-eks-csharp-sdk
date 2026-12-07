namespace AmazonEks.Requests.Capabilities;

/// <summary>
/// The inputs of the DeleteCapability operation.
/// </summary>
public sealed record DeleteCapabilityRequest
{
    /// <summary>
    /// The name of the Amazon EKS cluster that contains the capability you want to delete.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The name of the capability to delete.
    /// </summary>
    public required string CapabilityName { get; init; }
}
