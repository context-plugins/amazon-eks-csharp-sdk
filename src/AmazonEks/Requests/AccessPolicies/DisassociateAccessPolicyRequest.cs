namespace AmazonEks.Requests.AccessPolicies;

/// <summary>
/// The inputs of the DisassociateAccessPolicy operation.
/// </summary>
public sealed record DisassociateAccessPolicyRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The ARN of the IAM principal for the AccessEntry.
    /// </summary>
    public required string PrincipalArn { get; init; }

    /// <summary>
    /// The ARN of the policy to disassociate from the access entry. For a list of associated policies ARNs, use ListAssociatedAccessPolicies.
    /// </summary>
    public required string PolicyArn { get; init; }
}
