using AmazonEks.Models;

namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the CancelUpdate operation.
/// </summary>
public sealed record CancelUpdateRequest
{
    /// <summary>
    /// The name of the Amazon EKS cluster associated with the update.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The ID of the update to cancel.
    /// </summary>
    public required string UpdateId { get; init; }

    public ClustersUpdatesCancelUpdateRequest? Body { get; init; }
}
