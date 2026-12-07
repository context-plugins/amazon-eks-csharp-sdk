namespace AmazonEks.Requests.PodIdentityAssociations;

/// <summary>
/// The inputs of the DeletePodIdentityAssociation operation.
/// </summary>
public sealed record DeletePodIdentityAssociationRequest
{
    /// <summary>
    /// The cluster name that
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The ID of the association to be deleted.
    /// </summary>
    public required string AssociationId { get; init; }
}
