using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.ArchiveRule;

/// <summary>
/// The inputs of the UpdateArchiveRule2 operation.
/// </summary>
public sealed record UpdateArchiveRule2Request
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
