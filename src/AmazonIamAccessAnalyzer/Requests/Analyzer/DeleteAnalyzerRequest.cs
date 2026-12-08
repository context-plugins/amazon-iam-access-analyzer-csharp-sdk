namespace AmazonIamAccessAnalyzer.Requests.Analyzer;

/// <summary>
/// The inputs of the DeleteAnalyzer operation.
/// </summary>
public sealed record DeleteAnalyzerRequest
{
    /// <summary>
    /// The name of the analyzer to delete.
    /// </summary>
    public required string AnalyzerName { get; init; }

    /// <summary>
    /// A client token.
    /// </summary>
    public string? ClientToken { get; init; }
}
