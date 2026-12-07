namespace AmazonEks.Requests.Capabilities;

/// <summary>
/// The inputs of the DescribeCapability operation.
/// </summary>
public sealed record DescribeCapabilityRequest
{
    /// <summary>
    /// The name of the Amazon EKS cluster that contains the capability you want to describe.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The name of the capability to describe.
    /// </summary>
    public required string CapabilityName { get; init; }
}
