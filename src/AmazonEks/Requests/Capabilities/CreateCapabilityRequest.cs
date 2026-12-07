using AmazonEks.Models;

namespace AmazonEks.Requests.Capabilities;

/// <summary>
/// The inputs of the CreateCapability operation.
/// </summary>
public sealed record CreateCapabilityRequest
{
    /// <summary>
    /// The name of the Amazon EKS cluster where you want to create the capability.
    /// </summary>
    public required string ClusterName { get; init; }

    public ClustersCapabilitiesRequest? Body { get; init; }
}
