using System.Collections.Generic;

namespace AmazonEks.Requests.AddOns;

/// <summary>
/// The inputs of the DescribeAddonVersions operation.
/// </summary>
public sealed record DescribeAddonVersionsRequest
{
    /// <summary>
    /// The Kubernetes versions that you can use the add-on with.
    /// </summary>
    public string? KubernetesVersion { get; init; }

    /// <summary>
    /// The maximum number of results, returned in paginated output. You receive maxResults in a single page, along with a nextToken response element. You can see the remaining results of the initial request by sending another request with the returned nextToken value. This value can be between 1 and 100. If you don't use this parameter, 100 results and a nextToken value, if applicable, are returned.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The nextToken value returned from a previous paginated request, where maxResults was used and the results exceeded the value of that parameter. Pagination continues from the end of the previous results that returned the nextToken value. This value is null when there are no more results to return. This token should be treated as an opaque identifier that is used only to retrieve the next items in a list and not for other programmatic purposes.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The name of the add-on. The name must match one of the names returned by ListAddons .
    /// </summary>
    public string? AddonName { get; init; }

    /// <summary>
    /// The type of the add-on. For valid types, don't specify a value for this property.
    /// </summary>
    public IReadOnlyList<string>? Types { get; init; }

    /// <summary>
    /// The publisher of the add-on. For valid publishers, don't specify a value for this property.
    /// </summary>
    public IReadOnlyList<string>? Publishers { get; init; }

    /// <summary>
    /// The owner of the add-on. For valid owners, don't specify a value for this property.
    /// </summary>
    public IReadOnlyList<string>? Owners { get; init; }
}
