namespace AmazonEks.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that identifies the resource to list tags for.
    /// </summary>
    public required string ResourceArn { get; init; }
}
