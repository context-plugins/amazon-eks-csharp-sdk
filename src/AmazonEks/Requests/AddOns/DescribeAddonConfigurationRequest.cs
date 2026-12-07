namespace AmazonEks.Requests.AddOns;

/// <summary>
/// The inputs of the DescribeAddonConfiguration operation.
/// </summary>
public sealed record DescribeAddonConfigurationRequest
{
    /// <summary>
    /// The name of the add-on. The name must match one of the names returned by DescribeAddonVersions.
    /// </summary>
    public required string AddonName { get; init; }

    /// <summary>
    /// The version of the add-on. The version must match one of the versions returned by DescribeAddonVersions .
    /// </summary>
    public required string AddonVersion { get; init; }
}
