using AmazonEks.Models;

namespace AmazonEks.Requests.IdentityProviderConfigs;

/// <summary>
/// The inputs of the DescribeIdentityProviderConfig operation.
/// </summary>
public sealed record DescribeIdentityProviderConfigRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    public ClustersIdentityProviderConfigsDescribeRequest? Body { get; init; }
}
