namespace AmazonEks.Requests.FargateProfiles;

/// <summary>
/// The inputs of the DescribeFargateProfile operation.
/// </summary>
public sealed record DescribeFargateProfileRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The name of the Fargate profile to describe.
    /// </summary>
    public required string FargateProfileName { get; init; }
}
