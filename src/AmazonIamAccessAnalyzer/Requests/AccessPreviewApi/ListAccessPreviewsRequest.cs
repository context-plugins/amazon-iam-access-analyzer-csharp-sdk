namespace AmazonIamAccessAnalyzer.Requests.AccessPreviewApi;

/// <summary>
/// The inputs of the ListAccessPreviews operation.
/// </summary>
public sealed record ListAccessPreviewsRequest
{
    /// <summary>
    /// The ARN of the analyzer used to generate the access preview.
    /// </summary>
    public required string AnalyzerArn { get; init; }

    /// <summary>
    /// A token used for pagination of results returned.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }
}
