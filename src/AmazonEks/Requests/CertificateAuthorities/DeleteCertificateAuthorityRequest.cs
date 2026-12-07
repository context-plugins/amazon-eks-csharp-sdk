namespace AmazonEks.Requests.CertificateAuthorities;

/// <summary>
/// The inputs of the DeleteCertificateAuthority operation.
/// </summary>
public sealed record DeleteCertificateAuthorityRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The ID of the certificate authority to delete. You can't delete the certificate authority that's currently signing certificates for the cluster.
    /// </summary>
    public required string CertificateAuthorityId { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    public string? ClientRequestToken { get; init; }
}
