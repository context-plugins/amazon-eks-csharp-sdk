using AmazonEks.Models;

namespace AmazonEks.Requests.FargateProfiles;

/// <summary>
/// The inputs of the CreateFargateProfile operation.
/// </summary>
public sealed record CreateFargateProfileRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    public ClustersFargateProfilesRequest? Body { get; init; }
}
