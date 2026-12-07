using AmazonEks.Models;

namespace AmazonEks.Requests.CertificateAuthorities;

/// <summary>
/// The inputs of the CreateCertificateAuthority operation.
/// </summary>
public sealed record CreateCertificateAuthorityRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    public ClustersCertificateAuthoritiesRequest? Body { get; init; }
}
