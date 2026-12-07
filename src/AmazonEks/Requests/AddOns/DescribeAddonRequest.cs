namespace AmazonEks.Requests.AddOns;

/// <summary>
/// The inputs of the DescribeAddon operation.
/// </summary>
public sealed record DescribeAddonRequest
{
    /// <summary>
    /// The name of your cluster.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The name of the add-on. The name must match one of the names returned by ListAddons .
    /// </summary>
    public required string AddonName { get; init; }
}
