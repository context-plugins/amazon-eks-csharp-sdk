namespace AmazonEks.Requests.CertificateAuthorities;

/// <summary>
/// The inputs of the DescribeCertificateAuthority operation.
/// </summary>
public sealed record DescribeCertificateAuthorityRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The ID of the certificate authority to describe.
    /// </summary>
    public required string CertificateAuthorityId { get; init; }
}
