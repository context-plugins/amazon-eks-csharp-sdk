namespace AmazonEks.Requests.Updates;

/// <summary>
/// The inputs of the ListUpdates operation.
/// </summary>
public sealed record ListUpdatesRequest
{
    /// <summary>
    /// The name of the Amazon EKS cluster to list updates for.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The name of the Amazon EKS managed node group to list updates for.
    /// </summary>
    public string? NodegroupName { get; init; }

    /// <summary>
    /// The names of the installed add-ons that have available updates.
    /// </summary>
    public string? AddonName { get; init; }

    /// <summary>
    /// The name of the capability for which you want to list updates.
    /// </summary>
    public string? CapabilityName { get; init; }

    /// <summary>
    /// The nextToken value returned from a previous paginated request, where maxResults was used and the results exceeded the value of that parameter. Pagination continues from the end of the previous results that returned the nextToken value. This value is null when there are no more results to return. This token should be treated as an opaque identifier that is used only to retrieve the next items in a list and not for other programmatic purposes.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results, returned in paginated output. You receive maxResults in a single page, along with a nextToken response element. You can see the remaining results of the initial request by sending another request with the returned nextToken value. This value can be between 1 and 100. If you don't use this parameter, 100 results and a nextToken value, if applicable, are returned.
    /// </summary>
    public int? MaxResults { get; init; }
}
