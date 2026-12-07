using System.Collections.Generic;
using AmazonEks.Models.Enums;

namespace AmazonEks.Requests.Operations;

/// <summary>
/// The inputs of the DescribeClusterVersions operation.
/// </summary>
public sealed record DescribeClusterVersionsRequest
{
    /// <summary>
    /// The type of cluster to filter versions by.
    /// </summary>
    public string? ClusterType { get; init; }

    /// <summary>
    /// Maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Pagination token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Filter to show only default versions.
    /// </summary>
    public bool? DefaultOnly { get; init; }

    /// <summary>
    /// Include all available versions in the response.
    /// </summary>
    public bool? IncludeAll { get; init; }

    /// <summary>
    /// List of specific cluster versions to describe.
    /// </summary>
    public IReadOnlyList<string>? ClusterVersions { get; init; }

    /// <summary>
    /// This field is deprecated. Use versionStatus instead, as that field matches for input and output of this action. Filter versions by their current status.
    /// </summary>
    public StatusDescribeClusterVersions? Status { get; init; }

    /// <summary>
    /// Filter versions by their current status.
    /// </summary>
    public VersionStatusDescribeClusterVersions? VersionStatus { get; init; }
}
