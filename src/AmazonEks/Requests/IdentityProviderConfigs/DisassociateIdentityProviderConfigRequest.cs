using AmazonEks.Models;

namespace AmazonEks.Requests.IdentityProviderConfigs;

/// <summary>
/// The inputs of the DisassociateIdentityProviderConfig operation.
/// </summary>
public sealed record DisassociateIdentityProviderConfigRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    public ClustersIdentityProviderConfigsDisassociateRequest? Body { get; init; }
}
