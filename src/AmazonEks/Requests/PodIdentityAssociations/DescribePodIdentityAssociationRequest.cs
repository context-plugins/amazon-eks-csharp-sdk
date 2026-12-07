namespace AmazonEks.Requests.PodIdentityAssociations;

/// <summary>
/// The inputs of the DescribePodIdentityAssociation operation.
/// </summary>
public sealed record DescribePodIdentityAssociationRequest
{
    /// <summary>
    /// The name of the cluster that the association is in.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The ID of the association that you want the description of.
    /// </summary>
    public required string AssociationId { get; init; }
}
