namespace AmazonIamAccessAnalyzer.Requests.Analyzer;

/// <summary>
/// The inputs of the DeleteArchiveRule operation.
/// </summary>
public sealed record DeleteArchiveRuleRequest
{
    /// <summary>
    /// The name of the analyzer that associated with the archive rule to delete.
    /// </summary>
    public required string AnalyzerName { get; init; }

    /// <summary>
    /// The name of the rule to delete.
    /// </summary>
    public required string RuleName { get; init; }

    /// <summary>
    /// A client token.
    /// </summary>
    public string? ClientToken { get; init; }
}
