using AmazonEks.Models;

namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the AssumeRoleForPodIdentity operation.
/// </summary>
public sealed record AssumeRoleForPodIdentityRequest
{
    /// <summary>
    /// The name of the cluster for the request.
    /// </summary>
    public required string ClusterName { get; init; }

    public ClustersAssumeRoleForPodIdentityRequest? Body { get; init; }
}
