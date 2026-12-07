using System.Collections.Generic;
using AmazonEks.Models.Enums;

namespace AmazonEks.Requests.EksAnywhereSubscriptions;

/// <summary>
/// The inputs of the ListEksAnywhereSubscriptions operation.
/// </summary>
public sealed record ListEksAnywhereSubscriptionsRequest
{
    /// <summary>
    /// The maximum number of cluster results returned by ListEksAnywhereSubscriptions in paginated output. When you use this parameter, ListEksAnywhereSubscriptions returns only maxResults results in a single page along with a nextToken response element. You can see the remaining results of the initial request by sending another ListEksAnywhereSubscriptions request with the returned nextToken value. This value can be between 1 and 100. If you don't use this parameter, ListEksAnywhereSubscriptions returns up to 10 results and a nextToken value if applicable.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The nextToken value returned from a previous paginated ListEksAnywhereSubscriptions request where maxResults was used and the results exceeded the value of that parameter. Pagination continues from the end of the previous results that returned the nextToken value.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// An array of subscription statuses to filter on.
    /// </summary>
    public IReadOnlyList<IncludeStatus>? IncludeStatus { get; init; }
}
