namespace AmazonEks.Requests.AddOns;

/// <summary>
/// The inputs of the DeleteAddon operation.
/// </summary>
public sealed record DeleteAddonRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The name of the add-on. The name must match one of the names returned by ListAddons .
    /// </summary>
    public required string AddonName { get; init; }

    /// <summary>
    /// Specifying this option preserves the add-on software on your cluster but Amazon EKS stops managing any settings for the add-on. If an IAM account is associated with the add-on, it isn't removed.
    /// </summary>
    public bool? Preserve { get; init; }
}
