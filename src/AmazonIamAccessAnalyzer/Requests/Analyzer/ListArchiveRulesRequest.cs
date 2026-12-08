namespace AmazonIamAccessAnalyzer.Requests.Analyzer;

/// <summary>
/// The inputs of the ListArchiveRules operation.
/// </summary>
public sealed record ListArchiveRulesRequest
{
    /// <summary>
    /// The name of the analyzer to retrieve rules from.
    /// </summary>
    public required string AnalyzerName { get; init; }

    /// <summary>
    /// A token used for pagination of results returned.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in the request.
    /// </summary>
    public int? MaxResults { get; init; }
}
