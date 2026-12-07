namespace AmazonEks.Requests.Capabilities;

/// <summary>
/// The inputs of the ListCapabilities operation.
/// </summary>
public sealed record ListCapabilitiesRequest
{
    /// <summary>
    /// The name of the Amazon EKS cluster for which you want to list capabilities.
    /// </summary>
    public required string ClusterName { get; init; }

    /// <summary>
    /// The nextToken value returned from a previous paginated request, where maxResults was used and the results exceeded the value of that parameter. Pagination continues from the end of the previous results that returned the nextToken value. This value is null when there are no more results to return.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in a single call. To retrieve the remaining results, make another call with the returned nextToken value. If you don't specify a value, the default is 100 results.
    /// </summary>
    public int? MaxResults { get; init; }
}
