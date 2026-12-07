using AmazonEks.Models;

namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the ActivateCertificateAuthority operation.
/// </summary>
public sealed record ActivateCertificateAuthorityRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The ID of the certificate authority to activate as the cluster's signing certificate authority. This certificate authority must already exist on the cluster and have a distributionStatus of COMPLETE.
    /// </summary>
    public required string CertificateAuthorityId { get; init; }

    public ClustersCertificateAuthoritiesActivateRequest? Body { get; init; }
}
