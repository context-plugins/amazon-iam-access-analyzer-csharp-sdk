namespace AmazonIamAccessAnalyzer.Requests.Analyzer;

/// <summary>
/// The inputs of the GetArchiveRule operation.
/// </summary>
public sealed record GetArchiveRuleRequest
{
    /// <summary>
    /// The name of the analyzer to retrieve rules from.
    /// </summary>
    public required string AnalyzerName { get; init; }

    /// <summary>
    /// The name of the rule to retrieve.
    /// </summary>
    public required string RuleName { get; init; }
}
