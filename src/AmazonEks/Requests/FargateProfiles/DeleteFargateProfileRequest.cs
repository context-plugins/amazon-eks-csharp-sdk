namespace AmazonEks.Requests.FargateProfiles;

/// <summary>
/// The inputs of the DeleteFargateProfile operation.
/// </summary>
public sealed record DeleteFargateProfileRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The name of the Fargate profile to delete.
    /// </summary>
    public required string FargateProfileName { get; init; }
}
