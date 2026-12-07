using AmazonEks.Models;

namespace AmazonEks.Requests.IdentityProviderConfigs;

/// <summary>
/// The inputs of the AssociateIdentityProviderConfig operation.
/// </summary>
public sealed record AssociateIdentityProviderConfigRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    public ClustersIdentityProviderConfigsAssociateRequest? Body { get; init; }
}
