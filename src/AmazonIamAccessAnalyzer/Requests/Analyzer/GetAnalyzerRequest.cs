namespace AmazonIamAccessAnalyzer.Requests.Analyzer;

/// <summary>
/// The inputs of the GetAnalyzer operation.
/// </summary>
public sealed record GetAnalyzerRequest
{
    /// <summary>
    /// The name of the analyzer retrieved.
    /// </summary>
    public required string AnalyzerName { get; init; }
}
