using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.Analyzer;

/// <summary>
/// The inputs of the CreateArchiveRule operation.
/// </summary>
public sealed record CreateArchiveRuleRequest
{
    /// <summary>
    /// The name of the created analyzer.
    /// </summary>
    public required string AnalyzerName { get; init; }

    public AnalyzerArchiveRuleRequest? Body { get; init; }
}
