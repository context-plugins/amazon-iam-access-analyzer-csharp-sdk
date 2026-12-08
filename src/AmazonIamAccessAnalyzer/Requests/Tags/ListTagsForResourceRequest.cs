namespace AmazonIamAccessAnalyzer.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The ARN of the resource to retrieve tags from.
    /// </summary>
    public required string ResourceArn { get; init; }
}
