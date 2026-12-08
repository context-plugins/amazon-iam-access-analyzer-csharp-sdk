namespace AmazonIamAccessAnalyzer.Requests.AccessPreviewApi;

/// <summary>
/// The inputs of the GetAccessPreview operation.
/// </summary>
public sealed record GetAccessPreviewRequest
{
    /// <summary>
    /// The unique ID for the access preview.
    /// </summary>
    public required string AccessPreviewId { get; init; }

    /// <summary>
    /// The ARN of the analyzer used to generate the access preview.
    /// </summary>
    public required string AnalyzerArn { get; init; }
}
