namespace AmazonIamAccessAnalyzer.Requests.ArchiveRule;

/// <summary>
/// The inputs of the GetArchiveRule2 operation.
/// </summary>
public sealed record GetArchiveRule2Request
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
