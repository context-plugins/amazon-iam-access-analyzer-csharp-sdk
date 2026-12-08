using System.Collections.Generic;

namespace AmazonIamAccessAnalyzer.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The ARN of the resource to remove the tag from.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The key for the tag to add.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
