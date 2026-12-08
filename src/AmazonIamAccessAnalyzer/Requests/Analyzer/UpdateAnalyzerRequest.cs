using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.Analyzer;

/// <summary>
/// The inputs of the UpdateAnalyzer operation.
/// </summary>
public sealed record UpdateAnalyzerRequest
{
    /// <summary>
    /// The name of the analyzer to modify.
    /// </summary>
    public required string AnalyzerName { get; init; }

    public UpdateAnalyzerResponse? Body { get; init; }
}
