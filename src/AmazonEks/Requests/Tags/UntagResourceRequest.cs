using System.Collections.Generic;

namespace AmazonEks.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource to delete tags from.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The keys of the tags to remove.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
