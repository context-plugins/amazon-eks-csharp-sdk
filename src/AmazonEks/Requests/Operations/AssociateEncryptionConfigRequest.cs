using AmazonEks.Models;

namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the AssociateEncryptionConfig operation.
/// </summary>
public sealed record AssociateEncryptionConfigRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    public ClustersEncryptionConfigAssociateRequest? Body { get; init; }
}
