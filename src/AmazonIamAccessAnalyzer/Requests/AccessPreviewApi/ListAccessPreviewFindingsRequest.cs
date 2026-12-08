using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.AccessPreviewApi;

/// <summary>
/// The inputs of the ListAccessPreviewFindings operation.
/// </summary>
public sealed record ListAccessPreviewFindingsRequest
{
    /// <summary>
    /// The unique ID for the access preview.
    /// </summary>
    public required string AccessPreviewId { get; init; }

    public AccessPreviewRequestListAccessPreviewFindings? Body { get; init; }
}
