using AmazonEks.Models;

namespace AmazonEks.Requests.PodIdentityAssociations;

/// <summary>
/// The inputs of the UpdatePodIdentityAssociation operation.
/// </summary>
public sealed record UpdatePodIdentityAssociationRequest
{
    /// <summary>
    /// The name of the cluster that you want to update the association in.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The ID of the association to be updated.
    /// </summary>
    public required string AssociationId { get; init; }

    public ClustersPodIdentityAssociationsRequestUpdatePodIdentityAssociation? Body { get; init; }
}
