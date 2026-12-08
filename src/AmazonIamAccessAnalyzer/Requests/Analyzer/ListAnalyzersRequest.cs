namespace AmazonIamAccessAnalyzer.Requests.Analyzer;

/// <summary>
/// The inputs of the ListAnalyzers operation.
/// </summary>
public sealed record ListAnalyzersRequest
{
    /// <summary>
    /// A token used for pagination of results returned.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The type of analyzer.
    /// </summary>
    public string? Type { get; init; }
}
