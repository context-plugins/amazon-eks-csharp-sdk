namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the DeregisterCluster operation.
/// </summary>
public sealed record DeregisterClusterRequest
{
    /// <summary>
    /// The name of the connected cluster to deregister.
    /// </summary>
    public required string Name { get; init; }
}
