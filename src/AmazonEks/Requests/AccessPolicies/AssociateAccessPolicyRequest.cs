using AmazonEks.Models;

namespace AmazonEks.Requests.AccessPolicies;

/// <summary>
/// The inputs of the AssociateAccessPolicy operation.
/// </summary>
public sealed record AssociateAccessPolicyRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM user or role for the AccessEntry that you're associating the access policy to.
    /// </summary>
    public required string PrincipalArn { get; init; }

    public ClustersAccessEntriesAccessPoliciesRequest? Body { get; init; }
}
