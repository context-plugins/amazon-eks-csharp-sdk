using AmazonEks.Models;

namespace AmazonEks.Requests.PodIdentityAssociations;

/// <summary>
/// The inputs of the CreatePodIdentityAssociation operation.
/// </summary>
public sealed record CreatePodIdentityAssociationRequest
{
    /// <summary>
    /// The name of the cluster to create the EKS Pod Identity association in.
    /// </summary>
    public required string ClusterName { get; init; }

    public ClustersPodIdentityAssociationsRequest? Body { get; init; }
}
