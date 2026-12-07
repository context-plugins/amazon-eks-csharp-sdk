using AmazonEks.Models;

namespace AmazonEks.Requests.Capabilities;

/// <summary>
/// The inputs of the UpdateCapability operation.
/// </summary>
public sealed record UpdateCapabilityRequest
{
    /// <summary>
    /// The name of the Amazon EKS cluster that contains the capability you want to update configuration for.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The name of the capability to update configuration for.
    /// </summary>
    public required string CapabilityName { get; init; }

    public ClustersCapabilitiesRequestUpdateCapability? Body { get; init; }
}
