using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.Analyzer;

/// <summary>
/// The inputs of the UpdateArchiveRule operation.
/// </summary>
public sealed record UpdateArchiveRuleRequest
{
    /// <summary>
    /// The name of the analyzer to update the archive rules for.
    /// </summary>
    public required string AnalyzerName { get; init; }

    /// <summary>
    /// The name of the rule to update.
    /// </summary>
    public required string RuleName { get; init; }

    public AnalyzerArchiveRuleRequestUpdateArchiveRule? Body { get; init; }
}
