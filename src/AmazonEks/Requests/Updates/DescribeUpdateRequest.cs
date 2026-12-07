namespace AmazonEks.Requests.Updates;

/// <summary>
/// The inputs of the DescribeUpdate operation.
/// </summary>
public sealed record DescribeUpdateRequest
{
    /// <summary>
    /// The name of the Amazon EKS cluster associated with the update.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The ID of the update to describe.
    /// </summary>
    public required string UpdateId { get; init; }

    /// <summary>
    /// The name of the Amazon EKS node group associated with the update. This parameter is required if the update is a node group update.
    /// </summary>
    public string? NodegroupName { get; init; }

    /// <summary>
    /// The name of the add-on. The name must match one of the names returned by ListAddons . This parameter is required if the update is an add-on update.
    /// </summary>
    public string? AddonName { get; init; }

    /// <summary>
    /// The name of the capability for which you want to describe updates.
    /// </summary>
    public string? CapabilityName { get; init; }
}
